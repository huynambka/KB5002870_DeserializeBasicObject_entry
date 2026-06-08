using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class Receiver : IDisposable
{
	[Obsolete("this class is intended for unit testing purposes only")]
	protected class ReceiverSensor
	{
		private Receiver _receiver;

		public IQueueAccess QueueAccess => _receiver._queueAccess;

		public IQueuePerfMon QueuePerfMon => _receiver._perfMon;

		public IEnumerable<SqlReadonlyOrConnectionErrorAction> InitializeJobTriggerActions => _receiver._initializeJobTriggerActions;

		public ReceiverSensor(Receiver receiver)
		{
			if (receiver == null)
			{
				throw new ArgumentNullException("receiver");
			}
			_receiver = receiver;
		}
	}

	private Guid _siteId;

	private string _receiverName;

	private IQueueAccess _queueAccess;

	private IPlatformContext _context;

	private QueueSettings _settings;

	private IQueuePerfMon _perfMon;

	private Timer _periodicTasksTimer;

	private readonly Guid _receiverCorrelationUid = PSUtility.NewSequentialUid();

	private int _lastIdMarker = int.MaxValue;

	private int _activeJobsCount;

	private int _missedJobCount;

	private object _missedJobCountLock = new object();

	private HashSet<SqlReadonlyOrConnectionErrorAction> _initializeJobTriggerActions = new HashSet<SqlReadonlyOrConnectionErrorAction>();

	private object _initializeJobTriggerActionsLock = new object();

	private AlarmClock _alarmClock = new AlarmClock();

	private SafeCallbackManager _safeCallbackManager = new SafeCallbackManager();

	private readonly QueueConstants.QueueMsgType[] _perfMonMsgTypes = new QueueConstants.QueueMsgType[8]
	{
		QueueConstants.QueueMsgType.Unknown,
		QueueConstants.QueueMsgType.ACProjectSave,
		QueueConstants.QueueMsgType.ProjectPublish,
		QueueConstants.QueueMsgType.CBSRequest,
		QueueConstants.QueueMsgType.ReportingProjectPublish,
		QueueConstants.QueueMsgType.ReportingProjectDelete,
		QueueConstants.QueueMsgType.StatusApproval,
		QueueConstants.QueueMsgType.TimesheetSubmit
	};

	private object _callbackSyncLock = new object();

	private bool _timerJobsStopped;

	private bool _disposed;

	protected virtual Guid ServerUID => ((SPPersistedObject)SPServer.Local).Id;

	public int MissedJobCount => _missedJobCount;

	public string Name => _receiverName;

	public bool JobTriggerInitializationPhase { get; private set; }

	protected ReceiverSensor Sensor { get; private set; }

	public Guid SiteId => _siteId;

	public string SiteUrl => _context.Site.Url;

	public string ProjectDatabaseName
	{
		get
		{
			ProjectInstance projectInstance = _context.GetProjectInstance();
			if (projectInstance != null)
			{
				SPDatabase sPDatabase = projectInstance.ProjectServiceDatabase.SPDatabase;
				if ((SPPersistedObject)(object)sPDatabase != (SPPersistedObject)null)
				{
					return ((SPPersistedObject)sPDatabase).Name;
				}
			}
			return null;
		}
	}

	public SPObjectStatus ProjectDatabaseStatus => ProjectServerStorageState.GetProjectServerDatabaseStatus(_context);

	public int SleepingJobCount => _alarmClock.Count;

	public Receiver(Guid siteId)
	{
		Receiver receiver = this;
		bool success = false;
		try
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentException("siteId cannot be Guid.Empty", "siteId");
			}
			QueueUtils.RunActionWithIgnoreExceptionPredicate(delegate
			{
				receiver._siteId = siteId;
				receiver.JobTriggerInitializationPhase = true;
				receiver._context = receiver.CreatePlatformContext();
				receiver._settings = receiver.GetQueueSettings();
				receiver._context.SqlCommandTimeout = receiver._settings.SqlCommandTimeout;
				receiver._queueAccess = receiver.GetQueueAccess();
				receiver._perfMon = receiver.GetQueuePerfMon();
				receiver._perfMon.Enabled = receiver._settings.EnablePerfMon;
				receiver._perfMon.InitCounters();
				receiver._queueAccess.PerfMon = receiver._perfMon;
				receiver._receiverName = receiver.GetReceiverName();
				receiver._periodicTasksTimer = new Timer(receiver.PeriodicTasksTimerCallback, null, -1, -1);
				receiver._queueAccess.UnlockServerGroups(receiver.ServerUID, out var _);
				receiver._context.Error.SendEventTag(1936813164u, ULSCat.msoulscat_PS_ProjectServerQueue, PSUlsEventID.QueueSystemStartedSuccessfully, "ProjectQ");
				receiver.CreateRegisterSleepingJobAction();
				receiver.Sensor = new ReceiverSensor(receiver);
				success = true;
			}, IsSqlReadonlyOrConnectionError, out var isIgnorableException);
			if (isIgnorableException)
			{
				throw new QueueNotCreatedException();
			}
		}
		finally
		{
			if (!success)
			{
				Dispose(disposing: true);
			}
		}
	}

	public bool GetLogicalReadOnly()
	{
		return ProjectServerStorageState.GetLogicalReadOnly(_context.SiteId, GetReadOnlyServerSettings);
	}

	private ReadOnlyServerSettings GetReadOnlyServerSettings()
	{
		return ServerSettings.GetReadOnlySettings(_context);
	}

	public void InitializeJobTriggers()
	{
		_safeCallbackManager.RunCallbackAction(delegate
		{
			InitializeJobTriggersHelper();
			StartTimerJobs();
		}, GetSiteInactive);
	}

	private void InitializeJobTriggersHelper()
	{
		lock (_initializeJobTriggerActionsLock)
		{
			if (_initializeJobTriggerActions.Count <= 0)
			{
				return;
			}
			foreach (SqlReadonlyOrConnectionErrorAction initializeJobTriggerAction in _initializeJobTriggerActions)
			{
				initializeJobTriggerAction.Run();
			}
			_initializeJobTriggerActions.RemoveWhere((SqlReadonlyOrConnectionErrorAction action) => action.Completed);
			if (JobTriggerInitializationPhase)
			{
				_context.Error.SendTraceTag(1090769u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "receiver: {0}, completed initialize job triggers", _receiverName);
				JobTriggerInitializationPhase = false;
			}
			else
			{
				_context.Error.SendTraceTag(1622419u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "receiver: {0}, completed initialize job triggers via queue self healing mechanism", _receiverName);
			}
		}
	}

	private void CreatePickupPendingJobAction()
	{
		lock (_initializeJobTriggerActionsLock)
		{
			SqlReadonlyOrConnectionErrorAction item = new SqlReadonlyOrConnectionErrorAction(delegate
			{
				int waitingCorrelationCount = _queueAccess.GetWaitingCorrelationCount();
				_context.Error.SendTraceTag(905605u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "receiver: {0}, found totalCount = {1}", _receiverName, waitingCorrelationCount);
				NotifyJobsAvailableToLocalQueue(waitingCorrelationCount);
			}, IsSqlReadonlyOrConnectionError);
			_initializeJobTriggerActions.Add(item);
		}
	}

	private void CreateRegisterSleepingJobAction()
	{
		lock (_initializeJobTriggerActionsLock)
		{
			SqlReadonlyOrConnectionErrorAction item = new SqlReadonlyOrConnectionErrorAction(delegate
			{
				DateTime utcNow = DateTime.UtcNow;
				IEnumerable<Group> sleepingGroups = _queueAccess.GetSleepingGroups();
				foreach (Group item2 in sleepingGroups)
				{
					TimeSpan timeSpan = item2.WakeupTime - utcNow;
					_alarmClock.RegisterWait(timeSpan, item2.GroupId, _context.Site.ID);
					_context.Error.SendTraceTag(905606u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "receiver: {0}, registered group {1} with alarm clock with wait time {2}", _receiverName, item2.GroupId, timeSpan);
				}
			}, IsSqlReadonlyOrConnectionError);
			_initializeJobTriggerActions.Add(item);
		}
	}

	public void ReloadQueueSettings()
	{
		_safeCallbackManager.RunCallbackAction(delegate
		{
			int attemptNumber = 0;
			int maxAttempts = 2;
			if (PSUtility.BlockingGetFarmObject(delegate
			{
				attemptNumber++;
				if (attemptNumber < maxAttempts)
				{
					Thread.Sleep(TimeSpan.FromMinutes(1.0));
					return false;
				}
				return true;
			}, (object o) => SPFarm.Local, null, "SPFarm", out var _))
			{
				_settings = GetQueueSettings();
				_queueAccess.UpdateSettings(_settings.SqlRetryLimit, _settings.SqlRetryInterval);
				_perfMon.Enabled = _settings.EnablePerfMon;
				_context.Error.SendTraceTag(124694u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] settings reloaded for queue {0}", _context.Site.Url);
			}
		}, GetSiteInactive);
	}

	public void CancelJob(Guid jobId)
	{
		if (jobId == Guid.Empty)
		{
			throw new ArgumentException("jobId cannot be empty guid.", "jobId");
		}
		_safeCallbackManager.RunCallbackAction(delegate
		{
			MessageProcessor messageProcessor = MessageProcessor.LookupInstance(jobId);
			if (messageProcessor != null)
			{
				messageProcessor.Cancel();
				ULS.SendTraceTag(1869136u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "processed cancel for queue jobId {0}", jobId);
			}
			else
			{
				_queueAccess.GetGroupInfoForUID(out var msgGroup, out var _, out var _, null, jobId);
				if (msgGroup != null)
				{
					_queueAccess.CancelGroup(msgGroup, out var _, QueueConstants.AdminAction.CancelJob, cancelSendIncomplete: true, cancelLockedForReceiving: true, out var unlockedGroupCount);
					QueueUtils.NotifyJobsAvailableToQueueService(_context, unlockedGroupCount);
					ULS.SendTraceTag(1869137u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "cancelled queue job {0} in the database", jobId);
				}
				else
				{
					ULS.SendTraceTag(1869138u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "could not find job with jobId {0} in the database", jobId);
				}
			}
		});
	}

	public bool ExecuteJob(CancellationToken schedulerCancellationToken, Func<int> getSiteJobCount)
	{
		bool moreJobs = true;
		_context.EnsureDatabaseConnectionNotStale();
		_safeCallbackManager.RunCallbackAction(delegate
		{
			bool isIgnorableException = false;
			Group messageGroup = null;
			try
			{
				QueueUtils.RunActionWithIgnoreExceptionPredicate(delegate
				{
					moreJobs = ExecuteJobInternal(schedulerCancellationToken, out messageGroup);
					if (moreJobs && getSiteJobCount() == 0)
					{
						int processingServerCount = _queueAccess.GetProcessingServerCount();
						ULS.SendTraceTag(6953036u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Reached site job count 0 and current processing server count is {1}", _context.Site.Url, processingServerCount);
						if (processingServerCount < 10)
						{
							ULS.SendTraceTag(6953037u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Trigger polling jobs from DB - current processing server count is {1}", _context.Site.Url, processingServerCount);
							CreatePickupPendingJobAction();
							CreateRegisterSleepingJobAction();
						}
						else
						{
							ULS.SendTraceTag(6953038u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Not polling jobs from DB - current processing server count is {1}", _context.Site.Url, processingServerCount);
						}
					}
				}, (Exception ex3) => IsSqlReadonlyOrConnectionError(ex3) || IsPlatformContextConstructionError(ex3) || IsQueueIgnorableError(ex3), out isIgnorableException);
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex2)
			{
				ThrowHelper.ThrowIfTerminating(ex2);
				_context.Error.SendTraceTag(1446532u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Monitorable, "caught exception: {0}", ex2);
				_context.Error.SendEventTag(1446533u, ULSCat.msoulscat_PS_ProjectServerQueue, PSUlsEventID.QueueUnexpectedException, QueueConstants.QueueID.ProjectQ, ex2);
				if (messageGroup != null)
				{
					try
					{
						_queueAccess.CancelGroup(messageGroup, out var serverId, QueueConstants.AdminAction.CancelJob, cancelSendIncomplete: true, cancelLockedForReceiving: true, out var _);
						_queueAccess.CancelCorrelation(_context.ResId, messageGroup.CorrelationId, out var _, out serverId, cancelSendIncomplete: true);
						_context.Error.SendTraceTag(1446534u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "canceled group {0}, and all other groups in  correlation {1}, since it resulted in an exception.", messageGroup.GroupId, messageGroup.CorrelationId);
					}
					catch
					{
					}
				}
				JobExceptionHandlingCompleted();
			}
			if (isIgnorableException)
			{
				lock (_missedJobCountLock)
				{
					_missedJobCount++;
				}
			}
			ExecuteJobCompleted();
		}, GetSiteInactive);
		return moreJobs;
	}

	protected virtual void JobExceptionHandlingCompleted()
	{
	}

	protected virtual bool ExecuteJobInternal(CancellationToken schedulerCancellationToken, out Group messageGroup)
	{
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected O, but got Unknown
		if (_context != null)
		{
			CultureInfo cultureInfo = CultureInfo.GetCultureInfo(_context.LCID);
			if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo))
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo;
			}
		}
		if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
		{
			Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
		}
		_perfMon.ActiveThreads(_activeJobsCount);
		messageGroup = null;
		JobTicket jobTicket = null;
		_queueAccess.GetNextGroup(out messageGroup, out jobTicket, ServerUID);
		if (messageGroup != null)
		{
			_context.Error.SendTraceTag(905607u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "receiver {0}: GetNextGroup messageGroup={1}, jobTicket={2}, correlationId={3}", _receiverName, messageGroup.GroupId, jobTicket.JobUID, messageGroup.CorrelationId);
			while (messageGroup != null)
			{
				Group nextGroupInCorrelation = null;
				JobTicket nextGroupJobTicket = null;
				if (schedulerCancellationToken.IsCancellationRequested)
				{
					return false;
				}
				_ = messageGroup.ContextInfo.UlsCorrelationUid;
				string text = string.Format(CultureInfo.InvariantCulture, "QUEUE:{0}, group id = {1}", new object[2] { messageGroup.MessageType, messageGroup.GroupId });
				SPTaskUsageMonitoredScope val = new SPTaskUsageMonitoredScope(messageGroup.ContextInfo.DiagnosticsState, text);
				try
				{
					ProcessMessageGroup(schedulerCancellationToken, messageGroup, jobTicket, out nextGroupInCorrelation, out nextGroupJobTicket);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				if (nextGroupInCorrelation != null)
				{
					_context.Error.SendTraceTag(905610u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "receiver {0}: next group = {1}, job ticket = {2}, correlationId = {3}", _receiverName, nextGroupInCorrelation.GroupId, jobTicket.JobUID, nextGroupInCorrelation.CorrelationId);
				}
				else
				{
					_context.Error.SendTraceTag(905611u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "receiver {0}: next group = null", _receiverName);
				}
				messageGroup = nextGroupInCorrelation;
				jobTicket = nextGroupJobTicket;
			}
			return true;
		}
		_context.Error.SendTraceTag(905608u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "receiver {0}: GetNextGroup messageGroup=null", _receiverName);
		return false;
	}

	private void PeriodicTasksTimerCallback(object state)
	{
		_safeCallbackManager.RunCallbackAction(delegate
		{
			lock (_callbackSyncLock)
			{
				if (!_timerJobsStopped)
				{
					using (new SetCorrelationUidMonitor(_receiverCorrelationUid))
					{
						string name = string.Format(CultureInfo.InvariantCulture, "periodic tasks timer call for receiver: {0}", new object[1] { _receiverName });
						SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests(name);
						try
						{
							try
							{
								InitializeJobTriggersHelper();
							}
							catch (Exception ex)
							{
								ThrowHelper.ThrowIfTerminating(ex);
								_context.Error.SendTraceTag(1446535u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Monitorable, "caught exception in receiver's periodic tasks timer callback, ex = {0}", ex);
							}
							PeriodicTasksTimerCallbackCompleted();
							_periodicTasksTimer.Change(_settings.PeriodicTasksInterval, -1);
							return;
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
				}
			}
		}, GetSiteInactive);
	}

	private void StartTimerJobs()
	{
		lock (_callbackSyncLock)
		{
			if (!_timerJobsStopped)
			{
				_context.Error.SendTraceTag(83032u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "receiver: {0}, periodic tasks timer: periodic tasks interval = {1} ms, attempting start", _receiverName, _settings.PeriodicTasksInterval);
				_periodicTasksTimer.Change(0, -1);
				_context.Error.SendTraceTag(83033u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "receiver: {0}, periodic tasks timer: successfully started", _receiverName);
			}
		}
	}

	private void StopTimerJobs()
	{
		lock (_callbackSyncLock)
		{
			if (!_timerJobsStopped)
			{
				PSUtility.SafeDispose(ref _periodicTasksTimer);
				_timerJobsStopped = true;
			}
		}
	}

	private void ProcessMessageGroup(CancellationToken schedulerCancellationToken, Group messageGroup, JobTicket jobTicket, out Group nextGroupInCorrelation, out JobTicket nextGroupJobTicket)
	{
		nextGroupInCorrelation = null;
		nextGroupJobTicket = null;
		_lastIdMarker = _queueAccess.GetJobCountPerfMon(out var totalCount, _lastIdMarker, out var newJobCount);
		_perfMon.QueueDepth(totalCount, newJobCount);
		if (!messageGroup.EnsureValidGroupContext(_context))
		{
			_context.Error.SendTraceTag(1718774065u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[QUEUE] receiver {0}: Cancelling invalid group: {1}.", new object[2] { _receiverName, messageGroup.GroupId }));
			_queueAccess.CancelGroup(messageGroup, out var _, QueueConstants.AdminAction.CancelJob, cancelSendIncomplete: true, cancelLockedForReceiving: true, out var unlockedGroupCount);
			NotifyJobsAvailableToLocalQueue(unlockedGroupCount);
			return;
		}
		bool flag = true;
		if (messageGroup.RendezvousId.HasValue)
		{
			flag = _queueAccess.ValidateRendezvous(messageGroup.RendezvousId.Value);
		}
		if (flag)
		{
			if (messageGroup.WakeupTime <= DateTime.UtcNow)
			{
				_context.Error.SendTraceTag(1936813931u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "[QUEUE] receiver {0}: Starting group {1} type = {2} priority = {3}", _context.Site.Url, messageGroup.GroupId, messageGroup.MessageType, messageGroup.Priority);
				using (MessageProcessor messageProcessor = MessageProcessor.CreateInstance(schedulerCancellationToken, _context, messageGroup, jobTicket, _settings, _perfMon, QueueConstants.GroupState.LockedForReceiving, ServerUID))
				{
					try
					{
						Interlocked.Increment(ref _activeJobsCount);
						messageProcessor.Execute(out nextGroupInCorrelation, out nextGroupJobTicket);
						if (messageProcessor.MPContext.GroupAsleep)
						{
							_alarmClock.RegisterWait(messageProcessor.MPContext.WakeupTime, messageProcessor.MPContext.MessageGroup.GroupId, _context.Site.ID);
						}
					}
					finally
					{
						Interlocked.Decrement(ref _activeJobsCount);
					}
				}
				_queueAccess.AutoCompleteRendezvous();
				int num = _queueAccess.AutoReleaseRendezvousMessage();
				int num2 = 0;
				if (messageGroup.RendezvousId.HasValue)
				{
					_queueAccess.AutoClearRendezvous();
					num2 = _queueAccess.AutoClearRendezvousFilter();
				}
				int num3 = num + num2;
				if (num3 > 0)
				{
					NotifyJobsAvailableToLocalQueue(num3);
					DateTime utcNow = DateTime.UtcNow;
					IEnumerable<Group> sleepingGroups = _queueAccess.GetSleepingGroups();
					foreach (Group item in sleepingGroups)
					{
						TimeSpan timeSpan = item.WakeupTime - utcNow;
						_alarmClock.RegisterWait(timeSpan, item.GroupId, _context.Site.ID);
						_context.Error.SendTraceTag(905612u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "receiver: {0}, registered group {1} with alarm clock with wait time {2}", _receiverName, item.GroupId, timeSpan);
					}
				}
			}
			else
			{
				_context.Error.SendTraceTag(1936813934u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Group is sleeping: {1} type = {2}, correlation id={3}, wake up time = {4}", _context.Site.Url, messageGroup.GroupId, messageGroup.MessageType, messageGroup.CorrelationId, messageGroup.WakeupTime);
				_queueAccess.SetGroupState(messageGroup, QueueConstants.GroupState.Sleeping);
				DateTime utcNow2 = DateTime.UtcNow;
				TimeSpan waitTime = messageGroup.WakeupTime - utcNow2;
				_alarmClock.RegisterWait(waitTime, messageGroup.GroupId, _context.Site.ID);
			}
		}
		else
		{
			_context.Error.SendTraceTag(1936813945u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] receiver {0}: Invalid rendezvous: {1} type = {2}", _context.Site.Url, messageGroup.GroupId, messageGroup.MessageType);
			_queueAccess.CancelGroup(messageGroup, out var _, QueueConstants.AdminAction.CancelJob, cancelSendIncomplete: false, cancelLockedForReceiving: true, out var unlockedGroupCount2);
			NotifyJobsAvailableToLocalQueue(unlockedGroupCount2);
		}
		_perfMon.UpdateCounters();
	}

	public virtual bool GetSiteInactive()
	{
		return QueueUtils.IsSiteInactive(_siteId);
	}

	protected virtual IPlatformContext CreatePlatformContext()
	{
		return ContextFactory.CreatePlatformContextForQueue(_siteId, (SPUrlZone)0);
	}

	protected virtual QueueSettings GetQueueSettings()
	{
		return ProjectQueueService.Local.Settings;
	}

	protected virtual IQueueAccess GetQueueAccess()
	{
		return new ProjQueueAccess(_context, _settings.SqlRetryLimit, _settings.SqlRetryInterval, _settings.QueueTimeout);
	}

	protected virtual IQueuePerfMon GetQueuePerfMon()
	{
		return new QueuePerfMon(_context.Site.Url, _perfMonMsgTypes);
	}

	protected virtual string GetReceiverName()
	{
		return _context.Site.Url;
	}

	protected virtual void NotifyJobsAvailableToLocalQueue(int groupCount)
	{
		QueueUtils.NotifyJobsAvailableToQueueService(_context, groupCount);
	}

	protected virtual bool IsSqlReadonlyOrConnectionError(Exception ex)
	{
		if (QueueUtils.IsSqlReadonlyOrConnectionError(ex))
		{
			return true;
		}
		if (_context != null)
		{
			try
			{
				if (_context.IsReadOnly)
				{
					return true;
				}
			}
			catch (FileNotFoundException ex2)
			{
				_context.Error.SendTraceTag(1406683u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Monitorable, "encountered exception while checking for readonly state. ex: {0}", ex2);
			}
			catch (EndpointNotFoundException ex3)
			{
				_context.Error.SendTraceTag(1446536u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Monitorable, "encountered exception while checking for readonly state. ex: {0}", ex3);
			}
		}
		if (ex is InvalidOperationException)
		{
			return true;
		}
		return false;
	}

	protected virtual bool IsPlatformContextConstructionError(Exception ex)
	{
		if (!(ex is ProjectInstanceNotFoundException))
		{
			return ex is EndpointNotFoundException;
		}
		return true;
	}

	protected virtual bool IsQueueIgnorableError(Exception ex)
	{
		bool result = false;
		if (ex is UnauthorizedAccessException ex2)
		{
			_context.Error.SendTraceTag(1406684u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Monitorable, "caught queue ignorable error: {0}", ex2);
			result = true;
		}
		return result;
	}

	protected virtual void ExecuteJobCompleted()
	{
	}

	protected virtual void PeriodicTasksTimerCallbackCompleted()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				_safeCallbackManager.Dispose();
				StopTimerJobs();
				PSUtility.SafeDispose(ref _alarmClock);
				PSUtility.SafeDispose(ref _perfMon);
				PSUtility.SafeDispose(ref _context);
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
