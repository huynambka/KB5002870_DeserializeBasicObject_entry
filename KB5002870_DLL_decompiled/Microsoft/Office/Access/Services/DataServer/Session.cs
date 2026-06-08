using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using Microsoft.Office.Access.Services.DataServer.Operations;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class Session : EvictableItem
{
	internal enum WorkbookSizeStatus
	{
		Normal,
		AlmostTooLarge,
		TooLarge
	}

	internal enum RecurringOperationStatus
	{
		Normal,
		FailedOnce,
		FailedTwiceInARow,
		FailedThreeTimesInARow,
		FailedFourTimesInARow
	}

	[Flags]
	internal enum SetDirtyFlags
	{
		None = 0,
		OnlyStampLastChanged = 1,
		AvoidKeepingUndoUsageCount = 2
	}

	internal sealed class PrepareAsyncArgs : AsyncArgsWithCallback<PrepareAsyncArgs>
	{
		private WebMethodBehaviorAttribute m_behavior;

		private CommandParameter m_commandParameter;

		internal CommandParameter CommandParameter
		{
			get
			{
				return m_commandParameter;
			}
			set
			{
				m_commandParameter = value;
			}
		}

		internal WebMethodBehaviorAttribute Behavior
		{
			get
			{
				return m_behavior;
			}
			set
			{
				m_behavior = value;
			}
		}

		internal PrepareAsyncArgs()
		{
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}
	}

	private const uint SessionIdRandomNumberSize = 15u;

	private const int UndoStackMinimalLifetime = 180;

	private static int s_lastSessionNumericId;

	private SessionWorkbook m_sessionWorkbook;

	private SessionId m_sessionId;

	private ExcelServerApp m_app;

	private bool m_disposed;

	private bool m_responsive = true;

	private bool m_unresponsivePending;

	private AutoCounter m_sessionCounter;

	private int m_runningRequests;

	private LockInfo m_processingRequestLock = new LockInfo();

	private int m_sessionTimeout;

	private ITrustedLocation m_trustedLocation;

	private bool m_dirty;

	private bool m_autoSaving;

	private bool m_nextAutoSaveIsLast;

	private bool m_timeoutSet;

	private TimeStamp m_lastAutoSaveTimeStamp = new TimeStamp(stamp: true);

	private string m_tempWorkbookFilename;

	private LockInfo m_sessionReadyLock = new LockInfo();

	private NotificationManager m_sessionReadyNotificationManager;

	private Exception m_stateLoadAsyncException;

	private Wrapper<Session> m_autoSaveUsageCountKeeper;

	private Wrapper<Session> m_undoUsageCountKeeper;

	private bool m_recyclable;

	private bool m_donePreparing;

	private SessionSite m_site;

	private TimeStamp m_lastAccessed = new TimeStamp(stamp: true);

	private string m_transientEditSessionToken;

	private bool m_autoSaveOffline;

	private UserPrincipal m_userPrincipal;

	private bool m_shouldExpediteNextAutoSaveDueToClosing;

	private RecurringOperationStatus m_autoSaveStatus;

	private int m_decrementSessionsPerUserInNonEdit = -1;

	private LockInfo m_responsivenessLock = new LockInfo();

	private ResourceConsumptionTracker m_resTracker = new ResourceConsumptionTracker();

	internal SessionSite Site => m_site;

	internal string TransientEditSessionToken => m_transientEditSessionToken;

	internal Exception LoadWorkbookOnDemandException
	{
		get
		{
			return m_stateLoadAsyncException;
		}
		set
		{
			m_stateLoadAsyncException = value;
		}
	}

	internal bool IsDisposed => m_disposed;

	internal int NumericId
	{
		get
		{
			return m_site.NumericId;
		}
		private set
		{
			m_site.NumericId = value;
		}
	}

	internal bool IsResponsive => m_responsive;

	internal bool IsPendingUnresponsiveness => m_unresponsivePending;

	internal bool IsRecyclable => m_recyclable && !SessionId.EditMode && !IsProcessingRequest && m_sessionTimeout != -1 && Site.CheckIfCanCloseFromAttachedObjects(broadcastClose: false);

	internal ExcelServerApp ExcelApp => m_app;

	internal SessionId SessionId => m_sessionId;

	internal SessionWorkbook SessionWorkbook => m_sessionWorkbook;

	internal bool IsProcessingRequest => m_runningRequests > 0;

	internal UserPrincipal User
	{
		get
		{
			return m_userPrincipal;
		}
		private set
		{
			m_userPrincipal = value;
		}
	}

	internal int StateId
	{
		get
		{
			return m_site.StateId;
		}
		private set
		{
			m_site.StateId = value;
		}
	}

	internal bool ShouldExpediteNextAutoSaveDueToClosing
	{
		get
		{
			return m_shouldExpediteNextAutoSaveDueToClosing;
		}
		set
		{
			m_shouldExpediteNextAutoSaveDueToClosing = value;
		}
	}

	internal bool ShouldAvoidAutoSaveExpedition => m_autoSaveStatus != RecurringOperationStatus.Normal;

	internal bool LastAutoSaveFailed => m_autoSaveStatus != RecurringOperationStatus.Normal;

	internal ITrustedLocation TrustedLocationSettings
	{
		get
		{
			if (m_sessionId.EditMode && m_site != null)
			{
				return m_site.TrustedLocation;
			}
			if (!m_sessionId.EditMode)
			{
				return m_trustedLocation;
			}
			return null;
		}
		set
		{
			if (!m_sessionId.EditMode)
			{
				m_trustedLocation = value;
			}
		}
	}

	internal bool Dirty => m_dirty;

	internal bool SupportsAutoSave
	{
		get
		{
			if (m_sessionId != null)
			{
				return Site.IsEditMode;
			}
			return false;
		}
	}

	internal bool AutoSaveOffline => m_autoSaveOffline;

	internal string TempWorkbookFilename
	{
		get
		{
			CreateTempWorkbookFilename();
			return m_tempWorkbookFilename;
		}
	}

	internal bool DonePreparing => m_donePreparing;

	internal bool AutoSaving => m_autoSaving;

	internal TimeSpan LastAccessedAge => LastAccessed.GetAge();

	internal bool NextAutoSaveIsMarkedAsLast => m_nextAutoSaveIsLast;

	internal static bool HasSharedOlapSlicers => false;

	private static bool AllowUntrustedWorkbokDeserialization => false;

	private TimeStamp LastAccessed => m_lastAccessed;

	internal Session(ExcelServerApp app, SessionSite sessionSite, UnusedItemManager unusedItemManager, string quotaGroupID)
		: base(unusedItemManager, quotaGroupID)
	{
		Constructed = false;
		m_app = app;
		m_site = sessionSite;
		NumericId = Interlocked.Increment(ref s_lastSessionNumericId);
		m_transientEditSessionToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
		m_autoSaveOffline = false;
		m_autoSaveStatus = RecurringOperationStatus.Normal;
		Constructed = true;
	}

	public override int GetHashCode()
	{
		return m_sessionId.GetHashCode();
	}

	internal void SetRecyclable()
	{
		m_recyclable = true;
	}

	internal void MarkIncrementedSessionsPerUser()
	{
		m_decrementSessionsPerUserInNonEdit = 0;
	}

	internal void InitializeForView(int sessionKey, bool unnamedWorkbook, string subscriberId)
	{
		byte[] array = new byte[15];
		m_app.RandomNumberGenerator.GetBytes(array);
		SessionId sessionId = new ViewSessionId(sessionKey.ToString(CultureInfo.InvariantCulture) + Convert.ToBase64String(array));
		sessionId.UnnamedWorkbook = unnamedWorkbook;
		sessionId.SubscriberId = subscriberId;
		InternalInitialize(sessionId);
		User = UserPrincipal.CurrentPrincipal;
	}

	internal void InitializeForEdit(SessionId sessionId, int editSessionTimeout)
	{
		InternalInitialize(sessionId);
		SetTimeout(editSessionTimeout);
	}

	internal void InitializeForManagedServicesOnly(Uri url)
	{
		ITrustedLocation trustedLocation = ApplicationHost.SessionHost.GetTrustedLocation(url);
		if (trustedLocation == null)
		{
			ULS.SendTraceTag(78683u, UlsInformation.CalculationServer, ULSTraceLevel.High, "Session.InitializeForManagedServicesOnly: TrustedLocation for URL '{0}' not found.", url.OriginalString);
			throw new FileOpenException(AccessServerMessageId.InternalError, url.OriginalString);
		}
		SetTimeout(trustedLocation.NewWorkbookSessionTimeout);
		TrustedLocationSettings = trustedLocation;
		BumpStateId();
		SetDonePreparing();
	}

	internal void SetUnresponsive()
	{
		ULS.SendTraceTag(78684u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "Session.SetUnresponsive: Called. Session is {0}", SessionId);
		if (!m_responsive)
		{
			ULS.SendTraceTag(78685u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "Session.SetUnreponsive: Session is already unresponsive. SessionId={0}", SessionId);
			return;
		}
		using (new ExcelServerLock(m_responsivenessLock))
		{
			if (!m_responsive)
			{
				ULS.SendTraceTag(78686u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "Session.SetUnreponsive: Second check - session is already unresponsive. SessionId={0}", SessionId);
				return;
			}
			ReleaseAllSessionUsageCountKeepers();
			if (!m_sessionId.EditMode)
			{
				if (Interlocked.CompareExchange(ref m_decrementSessionsPerUserInNonEdit, 1, 0) == 0)
				{
					ExcelApp.SessionManager.DecrementSessionsPerUser(User, Site.SubscriberId);
				}
				m_site.StopUsingNonEditSession();
			}
			m_responsive = false;
		}
	}

	internal void SetUnresponsivePending()
	{
		ULS.SendTraceTag(78687u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "Session.SetUnresponsivePending: Called. Session is {0}", SessionId);
		m_unresponsivePending = true;
	}

	internal void ReleaseUndoUsageCountKeeperIfExpired()
	{
		if (Site.IsUndoEnabledInitialized && Site.IsUndoEnabled && m_site.LastStateChangeTimestamp.HasExpired(180) && m_undoUsageCountKeeper != null)
		{
			ULS.SendTraceTag(78688u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.ReleaseUndoUsageCountKeeperIfExpired: over {0} seconds have passed since the last edit on the session. Releasing the usage count on the session. SessionId={1}", 180, m_sessionId);
			ReleaseSessionUsageCount(ref m_undoUsageCountKeeper, "UndoStack");
		}
	}

	internal void ReleaseAllSessionUsageCountKeepers()
	{
		ReleaseSessionUsageCount(ref m_autoSaveUsageCountKeeper, "AutoSave");
		ReleaseSessionUsageCount(ref m_undoUsageCountKeeper, "UndoStack");
	}

	internal void PrepareAsync(UserOperation userOperation, AsyncHandler<PrepareAsyncArgs> callback, object userState)
	{
		CommandParameter commandParameter = userOperation.CommandParameter;
		WebMethodBehaviorAttribute webMethodBehavior = userOperation.ExcelServiceBase.WebMethodBehavior;
		PrepareAsyncArgs prepareAsyncArgs = new PrepareAsyncArgs();
		prepareAsyncArgs.SetCallback(callback);
		prepareAsyncArgs.UserState = userState;
		prepareAsyncArgs.CommandParameter = commandParameter;
		prepareAsyncArgs.Behavior = webMethodBehavior;
		bool flag = false;
		try
		{
			if (!IsResponsive)
			{
				SessionManager.ThrowInvalidSessionException(m_sessionId);
			}
			VerifyAndUpdateCredentials(userOperation.ExcelServiceBase.CollaborationUserId);
			VerifyApplication(commandParameter.AppPrincipalIdentifier);
			if (!Site.IsEditMode)
			{
				HandleTrimmedWorkbookReloading(prepareAsyncArgs);
				return;
			}
			if (!m_donePreparing && m_site.LoadWorkbookOnDemand)
			{
				try
				{
					NotificationManager notificationManager = null;
					using (new ExcelServerLock(m_sessionReadyLock))
					{
						if (m_sessionReadyNotificationManager == null)
						{
							if (!AllowUntrustedWorkbokDeserialization)
							{
								ULS.SendTraceTag(78723u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "Session.PrepareAsync: Due to access violation that occured in site {0}, denying openworkbook for file {1}", m_site.SubscriberId, m_site.WorkbookUrl);
								throw new FileOpenException(AccessServerMessageId.InternalError, m_site.WorkbookUrl);
							}
							m_sessionReadyNotificationManager = new NotificationManager(null);
							IssueLoadWorkbookOnDemand(commandParameter);
						}
						notificationManager = m_sessionReadyNotificationManager;
					}
					notificationManager.RegisterListener(PrepareSessionComplete, prepareAsyncArgs);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(78724u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "Session.PrepareAsync: Failed. Unlocking the original workbook. Exception={0}", ex);
					throw;
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				FinalizePrepare(prepareAsyncArgs);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(78725u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "Session.PrepareAsync: Caught an exception. Exception={0}", ex2);
			prepareAsyncArgs.SetCallback(null);
			prepareAsyncArgs.Dispose();
			throw;
		}
	}

	internal void EndRequest(WebMethodBehaviorAttribute webMethodBehavior, bool isEwrCall, ITrustedLocation trustedLocationSettings)
	{
		ULS.SendTraceTag(78726u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.EndRequest: Session.EndRequest called");
		SessionId.VerifyThreadCultures();
		if (trustedLocationSettings != null && !Site.IsEditMode)
		{
			if (webMethodBehavior.ForcesOpenSession && m_sessionWorkbook != null)
			{
				if (!Site.IsNewWorkbookMode)
				{
					if (isEwrCall)
					{
						SetTimeout(trustedLocationSettings.ShortSessionTimeout);
					}
					else
					{
						SetTimeout(trustedLocationSettings.SessionTimeout);
					}
				}
				else
				{
					SetTimeout(trustedLocationSettings.NewWorkbookSessionTimeout);
				}
			}
			else if (!Site.IsNewWorkbookMode)
			{
				SetTimeout(trustedLocationSettings.SessionTimeout);
			}
		}
		using (new ExcelServerLock(m_processingRequestLock))
		{
			LastAccessed.Stamp();
			m_runningRequests--;
			ULS.SendTraceTag(78728u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.EndRequest: Reducing session Running Request count. It is now:{0}", m_runningRequests);
		}
	}

	internal void EndRequest(Request request)
	{
		ITrustedLocation trustedLocationSettings = null;
		if (request.Session != null)
		{
			trustedLocationSettings = request.Session.TrustedLocationSettings;
		}
		EndRequest(request.WebMethodBehavior, request.CommandParameter.IsProtocolClientId("ms-ewa"), trustedLocationSettings);
	}

	internal void Cancel()
	{
		using (new ExcelServerLock(m_processingRequestLock, 540000))
		{
			if (IsProcessingRequest)
			{
				Site.OperationQueue.OperateOnCurrentlyRunningSites(CancelOperationSiteRequest);
				return;
			}
			ULS.SendTraceTag(78729u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.Cancel: CancelRequest WebMethod failed to set the internal cancel flag because there is no request to cancel, sessionId={0}", SessionId);
		}
	}

	internal void BumpStateId()
	{
		StateId++;
	}

	internal void SetDirty(SetDirtyFlags flags)
	{
		bool flag = (flags & SetDirtyFlags.OnlyStampLastChanged) != 0;
		bool flag2 = (flags & SetDirtyFlags.AvoidKeepingUndoUsageCount) != 0;
		bool flag3 = true;
		if (Site.IsEditMode)
		{
			flag3 = KeepSessionUsageCount(ref m_autoSaveUsageCountKeeper, "AutoSave");
		}
		if (flag3 && !flag2 && Site.IsEditMode && Site.IsUndoEnabledInitialized && Site.IsUndoEnabled)
		{
			flag3 = KeepSessionUsageCount(ref m_undoUsageCountKeeper, "UndoStack");
		}
		if (flag3)
		{
			if (!flag)
			{
				m_dirty = true;
			}
			m_site.LastStateChangeTimestamp.Stamp();
		}
	}

	internal void MarkNextAutoSaveIsLast()
	{
		m_nextAutoSaveIsLast = true;
	}

	internal void ClearNextAutoSaveIsLast()
	{
		m_nextAutoSaveIsLast = false;
	}

	internal bool NeedsAutoSaving(bool ignoreAutoSaveExpiry)
	{
		return IsResponsive && DonePreparing && SupportsAutoSave && !m_autoSaving && m_dirty && IsAutoSaveTimeStampExpired(ignoreAutoSaveExpiry);
	}

	internal bool PreAutoSave()
	{
		if (!IsResponsive)
		{
			return false;
		}
		m_autoSaving = true;
		CreateTempWorkbookFilename();
		return true;
	}

	internal void LogResourceUsage()
	{
		m_resTracker.LogSessionInterval(Site.AppPrincipalIdentifier, User.Name, Site.CalculateInternalMemorySize());
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (!m_disposed)
			{
				ULS.SendTraceTag(78732u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.Dispose: Disposing session. SessionId={0}", m_sessionId);
				m_resTracker.LogSessionEnd(Site.AppPrincipalIdentifier, User.Name, Site.CalculateInternalMemorySize());
				if (StateId == 1)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_EXCELSERVER_SESSIONS_VIEWONLY);
				}
				if (m_sessionCounter != null)
				{
					m_sessionCounter.Dispose();
					m_sessionCounter = null;
				}
				if (disposing && m_sessionWorkbook != null)
				{
					m_sessionWorkbook.Dispose();
					m_sessionWorkbook = null;
				}
				m_trustedLocation = null;
				m_disposed = true;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	protected override long CalculateInternalMemorySize()
	{
		return 0L;
	}

	protected override bool IsStale()
	{
		bool result = false;
		if (!IsResponsive)
		{
			ULS.SendTraceTag(78733u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.IsStale: Session was found stale due to its being unresponsive. SessionId={0}", SessionId);
			result = true;
		}
		else if (!m_donePreparing || IsProcessingRequest || m_sessionTimeout == -1)
		{
			result = false;
		}
		else if (m_timeoutSet && LastAccessed.HasExpired(m_sessionTimeout))
		{
			ULS.SendTraceTag(78734u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.IsStale: Session was found stale due to a session timeout. SessionId={0}", SessionId);
			result = true;
		}
		return result;
	}

	private bool KeepSessionUsageCount(ref Wrapper<Session> usageCountKeeper, string name)
	{
		bool result = true;
		if (usageCountKeeper == null)
		{
			try
			{
				ULS.SendTraceTag(78735u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.KeepSessionUsageCount: Creating a UsageCountKeeper so the session is not disposed prematurely. Keeper: {0} SessionId={1}", name, m_sessionId);
				usageCountKeeper = new Wrapper<Session>(this, useByCollection: true);
			}
			catch (UnusedItemManager.StalenessException)
			{
				ULS.SendTraceTag(78736u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "Session.KeepSessionUsageCount: Got Staleness exception when trying to SetDirty. Last changes will be lost. SessionId={0}", m_sessionId);
				result = false;
			}
		}
		return result;
	}

	private void ReleaseSessionUsageCount(ref Wrapper<Session> usageCountKeeper, string name)
	{
		if (usageCountKeeper != null)
		{
			ULS.SendTraceTag(78737u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.ReleaseSessionUsageCount: Releasing a UsageCountKeeper. Keeper: {0} SessionId={1}", name, m_sessionId);
			HelperMethods.SafeDispose(ref usageCountKeeper);
		}
	}

	private void SetDonePreparing()
	{
		if (Site.IsEditMode)
		{
			m_site.Ping(null);
		}
		m_donePreparing = true;
	}

	private void UpdateRegionalSettingsFromSessionSite()
	{
		ExcelServerRegionalSettings current = ExcelServerRegionalSettings.Current;
		string name = current.UICulture.Name;
		string dataCultureName = m_site.DataCultureName;
		string timeZone = m_site.TimeZone;
		ExcelServerRegionalSettings.SafeSetCurrentCulturesAndTimeZone(name, dataCultureName, timeZone);
		SessionId.RegionalSettings = ExcelServerRegionalSettings.Current.Clone();
		Site.SessionId = SessionId;
	}

	private void CancelOperationSiteRequest(OperationSite site)
	{
		try
		{
			if (!(site.Operation is UserOperation userOperation))
			{
				return;
			}
			Request request = userOperation.ExcelServiceBase.Request;
			if (request != null)
			{
				if (!request.IsCanceled)
				{
					request.IsCanceled = true;
					SQM.DpIncrementOne(SQMDP.DATAID_EXCELSERVER_SESSION_CANCELLEDREQUESTS);
					ULS.SendTraceTag(78738u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.CancelOperationSiteRequest: CancelRequest WebMethod succeeded in setting internal cancellation flag, sessionId={0}", SessionId);
				}
				else
				{
					ULS.SendTraceTag(78739u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.CancelOperationSiteRequest: CancelRequest WebMethod failed to set the internal cancel flag because the request has already been canceled by a previous CancelRequest WebMethod, sessionId={0}", SessionId);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(78741u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "Session.CancelOperationsSiteRequest: Failed to cancel operation properly. Error was: {0}", ex);
		}
	}

	private void HandleTrimmedWorkbookReloading(PrepareAsyncArgs args)
	{
		FinalizePrepare(args);
	}

	private void BeginRequest(WebMethodBehaviorAttribute webMethodBehavior)
	{
		ULS.SendTraceTag(78742u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.BeginRequest called.");
		SessionId.VerifyThreadCultures();
		VerifyOpenWorkbookComplete(webMethodBehavior);
		using (new ExcelServerLock(m_processingRequestLock, 540000))
		{
			if (webMethodBehavior.ForcesOpenSession && m_sessionWorkbook != null && m_sessionWorkbook.HasWorkbook && !Site.IsEditMode)
			{
				throw new SessionException(AccessServerMessageId.InternalError);
			}
			m_runningRequests++;
		}
	}

	private bool IsAutoSaveTimeStampExpired(bool ignoreAutoSaveExpiry)
	{
		return ignoreAutoSaveExpiry || m_lastAutoSaveTimeStamp.HasExpired(120);
	}

	private void FinalizePrepare(PrepareAsyncArgs args)
	{
		ULS.SendTraceTag(78744u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.FinalizePrepare: Called with aaid={0}", args.DisposableObjectId);
		CommandParameter commandParameter = args.CommandParameter;
		WebMethodBehaviorAttribute behavior = args.Behavior;
		try
		{
			if (LoadWorkbookOnDemandException != null)
			{
				args.Exception = LoadWorkbookOnDemandException;
			}
			else
			{
				try
				{
					if (!IsResponsive)
					{
						SessionManager.ThrowInvalidSessionException(m_sessionId);
					}
					if (args.Behavior.CreatesRequest)
					{
						BeginRequest(behavior);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(78745u, UlsInformation.CalculationServer, ULSTraceLevel.High, "Session.FinalizePrepare: There was an error when trying to finalize the call. Error was: {0}", ex);
					args.Exception = ex;
				}
				SQM.DpIncrementOne(SQMDP.DATAID_EXCELSERVER_SESSION_TOTALREQUESTS);
				if (behavior.ForcesOpenSession)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_EXCELSERVER_SESSION_TOTALSESSIONS);
				}
				if (commandParameter.IsProtocolClientId("ms-ewa"))
				{
					SQM.DpIncrementOne(SQMDP.DATAID_EXCELSERVER_SESSION_EWR_TOTAL_REQUESTS);
					if (behavior.ForcesOpenSession)
					{
						SQM.DpIncrementOne(SQMDP.DATAID_EXCELSERVER_SESSION_EWR_OPENED);
					}
					else if (!behavior.ClosesSession)
					{
						SQM.DpIncrementOne(SQMDP.DATAID_EXCELSERVER_SESSION_EWR_NAVIGATION_REQUESTS);
					}
				}
			}
			ULS.SendTraceTag(78746u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.FinalizePrepare: Finished processing. Will call the PrepareAsync callback.");
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(78747u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "Session.FinalizePrepare: Error occurred when trying to finish the PrepareAsync call. Error was: {0}", ex2);
			if (!args.HasError)
			{
				args.Exception = ex2;
			}
		}
		finally
		{
			args.OneTimeCallback(args);
			args.Dispose();
		}
	}

	private void VerifyAndUpdateCredentials(string collborationUserId)
	{
		UserPrincipal currentPrincipal = UserPrincipal.CurrentPrincipal;
		if (currentPrincipal == null)
		{
			return;
		}
		if (!Site.IsEditMode)
		{
			Site.VerifyCredentialsMatch(User);
		}
		if (!(currentPrincipal.Identity is WorkOnBehalfIdentity))
		{
			return;
		}
		if (!Site.IsEditMode)
		{
			User = currentPrincipal;
			return;
		}
		SessionSite.CollaborationInfoPropertySetter setter = delegate(SessionSite.CollaborationInfo collaborationInfo)
		{
			collaborationInfo.User = currentPrincipal;
		};
		m_site.SetCollaborationInfoProperty(collborationUserId, setter);
	}

	private void VerifyApplication(string appPrincipalIdentifier)
	{
		if (Site.AppPrincipalIdentifier != appPrincipalIdentifier)
		{
			ULS.SendTraceTag(2208795u, UlsInformation.CalculationServer, ULSTraceLevel.High, "Session.VerifyApplication: Session application principal={0}, request provided application principal={1}", Site.AppPrincipalIdentifier, appPrincipalIdentifier);
			SessionManager.ThrowInvalidSessionException(SessionId);
		}
	}

	private void IssueLoadWorkbookOnDemand(CommandParameter parameter)
	{
		ExcelServerThreadPool.QueueUserWorkItem(LoadWorkbookOnDemandJob, parameter);
	}

	private void LoadWorkbookOnDemandJob(object o)
	{
		ULS.SendTraceTag(78750u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.LoadWorkbookOnDemand: Starting.");
		try
		{
			UpdateRegionalSettingsFromSessionSite();
			ULS.SendTraceTag(78751u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "Session.LoadWorkbookOnDemand: Loading workbook on demand. SessionId={0}", m_sessionId);
			CommandParameter commandParameter = (CommandParameter)o;
			Request request = new Request(this, WebMethodBehaviorAttribute.GetWebMethodBehavior(WebMethodType.OpenSession), commandParameter.RequestSiteId);
			ManagedContext.Current.SetRequest(request);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(78753u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "Session.LoadWorkbookOnDemand: Error when running the job. Unlocking the original workbook. Exception={0} SessionId={1}", ex, m_sessionId);
			if (ExceptionHelper.IsUnrecoverable(ex))
			{
				LoadWorkbookOnDemandException = ex;
			}
			else
			{
				ULS.SendTraceTag(78754u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.LoadWorkbookOnDemand: Exception was recoverable. Converting it into an UnableToLoadEditSession. SessionId={0}", m_sessionId);
				string identifier = m_sessionId.Identifier;
				ULSEvent.eventAccSrvWorkbookLoadFailed_sss.Send(identifier, m_sessionId.ToString(), UserPrincipal.CurrentIdentityNameForTrace);
				LoadWorkbookOnDemandException = new SessionException(AccessServerMessageId.InternalError);
			}
			NotificationManager sessionReadyNotificationManager = m_sessionReadyNotificationManager;
			sessionReadyNotificationManager.Signal();
		}
	}

	private void PrepareSessionComplete(NotificationManager.AsyncArgs args)
	{
		ULS.SendTraceTag(78786u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.PrepareSessionComplete: Got Session callback from notification manager for PrepareAsync. Will now try to call callback. aaid={0}", args.DisposableObjectId);
		PrepareAsyncArgs prepareAsyncArgs = (PrepareAsyncArgs)args.UserState;
		try
		{
			if (args.HasError)
			{
				prepareAsyncArgs.Exception = args.Exception;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(78787u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "Session.PrepareSessionComplete: Exception occurred when trying to begin the request here. Error is {0}.", ex);
			prepareAsyncArgs.Exception = ex;
		}
		finally
		{
			FinalizePrepare(prepareAsyncArgs);
		}
	}

	private void CreateTempWorkbookFilename()
	{
		if (string.IsNullOrEmpty(m_tempWorkbookFilename))
		{
			string identifier = m_sessionId.Identifier;
			string extension = Path.GetExtension(identifier);
			m_tempWorkbookFilename = ExcelServerApp.CreateTempFilename(extension);
		}
	}

	private void SetTimeout(int timeoutInSeconds)
	{
		if (!m_timeoutSet || m_sessionTimeout != timeoutInSeconds)
		{
			m_sessionTimeout = timeoutInSeconds;
			m_timeoutSet = true;
			ULS.SendTraceTag(78796u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.SetTimeout: Session timeout is set to {0} seconds. SessionId={1}", m_sessionTimeout, SessionId);
		}
	}

	private void VerifyOpenWorkbookComplete(WebMethodBehaviorAttribute webMethodBehavior)
	{
		if (!webMethodBehavior.RequiresReadyWorkbook || (m_sessionWorkbook != null && m_sessionWorkbook.OpenWorkbookComplete))
		{
			return;
		}
		ULS.SendTraceTag(78797u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.VerifyOpenWorkbookComplete An operation that requires OpenWorkbook to be complete was tried to be invoked, while OpenWorkbook has not been completed successfully.");
		throw new UnspecifiedRecoverableException("Expecting a confirmation from openWorkbook - cannot perform the operation");
	}

	private void InternalInitialize(SessionId sessionId)
	{
		m_sessionCounter = new AutoCounter(PerfCounter.PerfCounterId.EsEcsAverageSessionTime, PerfCounter.PerfCounterId.EsEcsAverageSessionTimeBase, PerfCounter.PerfCounterId.EsEcsSessionsPerSecond, PerfCounter.PerfCounterId.EsEcsActiveSessions);
		m_sessionId = sessionId;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(m_sessionId.ToString());
		if (m_sessionId.EditMode)
		{
			stringBuilder.Append(", transientSessionToken=");
			stringBuilder.Append(m_transientEditSessionToken);
		}
		SetNameForTrace(stringBuilder.ToString());
		m_resTracker.LogSessionStart(SessionId, SafeNativeMethods.GetCurrentThreadId());
		ULS.SendTraceTag(78798u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Session.InternalInitialize: New Session: SessionId={0}", stringBuilder);
	}
}
