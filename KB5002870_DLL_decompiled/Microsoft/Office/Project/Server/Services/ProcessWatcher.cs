using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Services;

internal class ProcessWatcher : IDisposable
{
	[Obsolete("this class is intended for unit testing purposes only")]
	protected class ProcessWatcherSensor
	{
		private ProcessWatcher _processWatcher;

		public string ExecPath => _processWatcher._execPath;

		public string ServiceName => _processWatcher._serviceName;

		public IEnumerable<WaitHandle> ExecWatcherWaitHandles => _processWatcher._execWatcherWaitHandles;

		public IEnumerable<KeyValuePair<Guid, IExecProcess>> ExecProcessTable => _processWatcher._execProcessTable;

		public WaitHandle WatcherWatcherSignal => _processWatcher._watcherWatcherSignal;

		public Thread ProcessWatcherThread => _processWatcher._processWatcherThread;

		public event EventHandler<EventArgs> RefreshExecServicesCompleted;

		public event EventHandler<EventArgs> FarmUpgradeActionCompleted;

		public event EventHandler<EventArgs> RestartExecServicesCompleted;

		public event EventHandler<EventArgs> ProcesssWatcherThreadCompleted;

		public ProcessWatcherSensor(ProcessWatcher processWatcher)
		{
			_processWatcher = processWatcher;
		}

		public void OnRefreshExecServicesCompleted()
		{
			EventArgs empty = EventArgs.Empty;
			if (this.RefreshExecServicesCompleted != null)
			{
				this.RefreshExecServicesCompleted(this, empty);
			}
		}

		public void OnFarmUpgradeActionCompleted()
		{
			EventArgs empty = EventArgs.Empty;
			if (this.FarmUpgradeActionCompleted != null)
			{
				this.FarmUpgradeActionCompleted(this, empty);
			}
		}

		public void OnRestartExecServicesCompleted()
		{
			EventArgs empty = EventArgs.Empty;
			if (this.RestartExecServicesCompleted != null)
			{
				this.RestartExecServicesCompleted(this, empty);
			}
		}

		public void OnProcessWatcherThreadCompleted()
		{
			EventArgs empty = EventArgs.Empty;
			if (this.ProcesssWatcherThreadCompleted != null)
			{
				this.ProcesssWatcherThreadCompleted(this, empty);
			}
		}
	}

	private readonly TimeSpan _waitForShutdownTimeout = new TimeSpan(0, 0, 10);

	private readonly TimeSpan _refreshSSPListCheckInterval = new TimeSpan(0, 0, 60);

	private readonly TimeSpan _refreshSSPListInterval = new TimeSpan(0, 0, 120);

	private readonly Guid _ulsCorrelationUid = PSUtility.NewSequentialUid();

	private readonly string _serviceName;

	private readonly string _execPath;

	private readonly object _updateLockObject = new object();

	private readonly string _receiverName;

	private readonly TimeSpan maxBackoffTime = new TimeSpan(0, 30, 0);

	private readonly TimeSpan initialBackoffTime = new TimeSpan(0, 0, 1);

	private WaitHandle[] _execWatcherWaitHandles;

	private ManualResetEvent _stopSignal = new ManualResetEvent(initialState: false);

	private ManualResetEvent _watcherWatcherSignal = new ManualResetEvent(initialState: false);

	private Thread _processWatcherThread;

	private Thread _watcherWatcherThread;

	private Dictionary<Guid, IExecProcess> _execProcessTable;

	private DateTime _lastObjectUpdate;

	private DateTime _lastRefresh;

	private bool _disposed;

	private DateTime LastObjectUpdate
	{
		get
		{
			lock (_updateLockObject)
			{
				return _lastObjectUpdate;
			}
		}
		set
		{
			lock (_updateLockObject)
			{
				_lastObjectUpdate = value;
			}
		}
	}

	protected ProcessWatcherSensor Sensor { get; private set; }

	public ProcessWatcher(string serviceName, string execPath)
	{
		ULS.CorrelationStart(_ulsCorrelationUid);
		_serviceName = serviceName;
		_execPath = execPath;
		_receiverName = string.Format(CultureInfo.InvariantCulture, "Process Watcher {0} {1}", new object[2] { _serviceName, _execPath });
		LastObjectUpdate = DateTime.UtcNow;
		_lastRefresh = LastObjectUpdate;
		RegisterForFarmConfigChangeEvents();
		Sensor = new ProcessWatcherSensor(this);
	}

	public void Start()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProcessWatcher");
		ULS.SendTraceTag(947545141u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] {0}: starting up", _serviceName);
		_stopSignal.Reset();
		_execProcessTable = new Dictionary<Guid, IExecProcess>();
		SetupWatcherWaitHandles();
		ULS.SendTraceTag(947545142u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] {0}: starting process watcher", _serviceName);
		_watcherWatcherSignal.Reset();
		_watcherWatcherThread = new Thread(WatcherWatcherThread);
		_watcherWatcherThread.Start();
		_processWatcherThread = new Thread(ProcessWatcherThread);
		_processWatcherThread.Start();
		ULS.SendTraceTag(947545143u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] {0}: started", _serviceName);
	}

	public void Stop()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProcessWatcher");
		_stopSignal.Set();
		_watcherWatcherThread.Join();
		_processWatcherThread.Join();
		StopAllWorkers();
		ULS.SendTraceTag(947545145u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] {0}: stopped", _serviceName);
	}

	private void StopAllWorkers()
	{
		if (_execProcessTable.Count <= 0)
		{
			return;
		}
		Dictionary<Guid, IExecProcess> execProcessTable = _execProcessTable;
		_execProcessTable = new Dictionary<Guid, IExecProcess>();
		WaitHandle[] array = new WaitHandle[execProcessTable.Count];
		int num = 0;
		foreach (IExecProcess value in execProcessTable.Values)
		{
			ULS.SendTraceTag(1630549621u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[SERVICE] {0}: ProcessWatcher stopping child process for {1} service name {2}", _serviceName, value.SAGuid, value.ServiceName);
			array[num++] = value.WaitHandle;
			value.Stop();
		}
		ULS.SendTraceTag(1630549622u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[SERVICE] {0}", _serviceName + ": waiting for child processes to shutdown");
		WaitMany.WaitOnceForAll(array, _waitForShutdownTimeout, exitContext: true);
		foreach (IExecProcess value2 in execProcessTable.Values)
		{
			value2.Dispose();
		}
	}

	private void ProcessWatcherThread()
	{
		ULS.CorrelationStart(_ulsCorrelationUid);
		try
		{
			ULS.SendTraceTag(947545185u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[SERVICE] {0}: ProcessWatcher started", _serviceName);
			TimeSpan timeSpan = initialBackoffTime;
			DateTime utcNow = DateTime.UtcNow;
			if (!RefreshExecServices())
			{
				return;
			}
			while (true)
			{
				int signaledHandleIndex;
				bool flag = WaitOnExecWaitHandles(_execWatcherWaitHandles, _refreshSSPListCheckInterval, exitContext: true, out signaledHandleIndex);
				if (signaledHandleIndex == 0)
				{
					break;
				}
				if (!flag)
				{
					if (IsFarmUpgrading())
					{
						StopAllWorkers();
						SetupWatcherWaitHandles();
						Sensor.OnFarmUpgradeActionCompleted();
					}
					else if (CanRefreshSSPList())
					{
						ULS.SendTraceTag(960000304u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "[SERVICE] {0}: Responding to FarmConfigurationChange", _serviceName);
						if (!RefreshExecServices())
						{
							ULS.SendTraceTag(926670u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] {0}: exiting from ProcessWatcherThread", _serviceName);
							return;
						}
					}
					continue;
				}
				ULS.SendTraceTag(947545186u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] {0}: ProcessWatcher signaled", _serviceName);
				if (DateTime.UtcNow.Subtract(utcNow).TotalHours > 2.0)
				{
					timeSpan = initialBackoffTime;
					ULS.SendTraceTag(19269662u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[SERVICE] {0}: Resetting backoff time", _serviceName);
				}
				bool flag2 = RestartExecServices(timeSpan);
				timeSpan = ((timeSpan.Add(timeSpan) > maxBackoffTime) ? maxBackoffTime : timeSpan.Add(timeSpan));
				utcNow = DateTime.UtcNow;
				if (flag2)
				{
					continue;
				}
				ULS.SendTraceTag(926671u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] {0}: exiting from ProcessWatcherThread", _serviceName);
				return;
			}
			ULS.SendTraceTag(947545187u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[SERVICE] {0}: ProcessWatcher exiting", _serviceName);
		}
		catch (Exception ex)
		{
			GeneralExceptionHandler.SendExceptionTag(947545188u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex, "[SERVICE] {0}: ProcessWatcher exiting due to exception", _serviceName);
			_watcherWatcherSignal.Set();
		}
		finally
		{
			Sensor.OnProcessWatcherThreadCompleted();
		}
	}

	private void WatcherWatcherThread()
	{
		ULS.CorrelationStart(_ulsCorrelationUid);
		bool flag = false;
		do
		{
			WaitMany.WaitAny(new WaitHandle[2] { _stopSignal, _watcherWatcherSignal }, out var signalledWaitHandleIndex);
			if (signalledWaitHandleIndex == 1)
			{
				_processWatcherThread.Join();
				if (!_stopSignal.WaitOne(GetProcessWatcherRestartPeriod()))
				{
					_watcherWatcherSignal.Reset();
					ULS.SendTraceTag(947545190u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] {0}: ProcessWatcher restarting", _serviceName);
					_processWatcherThread = new Thread(ProcessWatcherThread);
					_processWatcherThread.Start();
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		while (!flag);
	}

	private bool RefreshExecServices()
	{
		try
		{
			if (!TryGetLatestPsiServiceAppIds(out var latestPsiServiceAppIds))
			{
				return false;
			}
			HashSet<Guid> latestItems = latestPsiServiceAppIds.ToSet();
			HashSet<Guid> currentItems = _execProcessTable.Keys.ToSet();
			PSUtility.GetChangedItems(currentItems, latestItems, out var newItems, out var oldItems);
			bool flag = false;
			foreach (Guid item in oldItems)
			{
				flag = true;
				ULS.SendTraceTag(947545191u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] {0}: Stopping service for deleted SSP: {1}", _serviceName, item);
				_execProcessTable[item].Stop();
				_execProcessTable[item].WaitHandle.WaitOne(_waitForShutdownTimeout, exitContext: true);
				_execProcessTable[item].Dispose();
				_execProcessTable.Remove(item);
			}
			foreach (Guid item2 in newItems)
			{
				flag = true;
				ULS.SendTraceTag(947545193u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] {0}: starting service for new SSP: {1}", _serviceName, item2);
				if (!TryCreateExecProcess(item2, -1, out var execProcess))
				{
					return false;
				}
				_execProcessTable.Add(item2, execProcess);
				execProcess.Start();
			}
			if (flag)
			{
				SetupWatcherWaitHandles();
				ULS.SendTraceTag(947545194u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] {0}: Updated SSP services", _serviceName);
			}
			_lastRefresh = DateTime.UtcNow;
			return true;
		}
		finally
		{
			Sensor.OnRefreshExecServicesCompleted();
		}
	}

	private bool RestartExecServices(TimeSpan backoffTime)
	{
		try
		{
			List<KeyValuePair<Guid, IExecProcess>> list = _execProcessTable.ToList();
			List<ExecProcessInfo> list2 = new List<ExecProcessInfo>();
			foreach (KeyValuePair<Guid, IExecProcess> item2 in list)
			{
				Guid key = item2.Key;
				IExecProcess value = item2.Value;
				if (value.Signaled && !value.NamedEvent.WaitOne(0))
				{
					ULS.SendTraceTag(947545195u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SERVICE] {0}: ProcessWatcher restarting service for service app {1}, id {2}, service name {3}", _serviceName, value.ServiceAppName, value.SAGuid, value.ServiceName);
					ExecProcessInfo item = new ExecProcessInfo(value);
					list2.Add(item);
					value.Dispose();
					_execProcessTable.Remove(key);
				}
			}
			if (list2.Count > 0)
			{
				ULS.SendTraceTag(19269663u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Sleeping for {0} seconds before retrying service start", backoffTime.TotalSeconds);
				Thread.Sleep(backoffTime);
			}
			foreach (ExecProcessInfo item3 in list2)
			{
				if (!TryCreateExecProcess(item3.SAGuid, item3.WaitHandleIndex, out var execProcess))
				{
					return false;
				}
				_execProcessTable[item3.SAGuid] = execProcess;
				_execProcessTable[item3.SAGuid].Start();
				_execWatcherWaitHandles[execProcess.WaitHandleIndex] = execProcess.WaitHandle;
			}
			return true;
		}
		finally
		{
			Sensor.OnRestartExecServicesCompleted();
		}
	}

	private void SetupWatcherWaitHandles()
	{
		_execWatcherWaitHandles = new WaitHandle[_execProcessTable.Count + 1];
		_execWatcherWaitHandles[0] = _stopSignal;
		int num = 1;
		foreach (IExecProcess value in _execProcessTable.Values)
		{
			_execWatcherWaitHandles[num] = value.WaitHandle;
			value.WaitHandleIndex = num;
			num++;
		}
	}

	protected virtual bool IsFarmUpgrading()
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			SPPersistedObject obj = local.GetObject("job-upgrade", ((SPPersistedObject)local.TimerService).Id, typeof(SPUpgradeJobDefinition));
			SPUpgradeJobDefinition val = (SPUpgradeJobDefinition)(object)((obj is SPUpgradeJobDefinition) ? obj : null);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null && val.IsRunning)
			{
				LastObjectUpdate = DateTime.UtcNow;
				return true;
			}
		}
		return false;
	}

	protected virtual bool TryGetLatestPsiServiceAppIds(out IEnumerable<Guid> latestPsiServiceAppIds)
	{
		List<Guid> list = (List<Guid>)(latestPsiServiceAppIds = new List<Guid>());
		try
		{
			PsiService farmObject = null;
			if (!PSUtility.BlockingGetFarmObject(() => _stopSignal.WaitOne(TimeSpan.FromMinutes(1.0)), (object o) => PsiService.Local, null, "PsiService.Local", out farmObject))
			{
				ULS.SendTraceTag(5804888u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Monitorable, "Could not get the local psi service application");
				return false;
			}
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)farmObject).Applications)
			{
				PsiServiceApplication psiServiceApplication = item as PsiServiceApplication;
				if ((SPPersistedObject)(object)psiServiceApplication != (SPPersistedObject)null)
				{
					list.Add(((SPPersistedObject)psiServiceApplication).Id);
					ULS.SendTraceTag(595587u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "adding psi service app {0}, id {1}.", ((SPPersistedObject)psiServiceApplication).Name, ((SPPersistedObject)psiServiceApplication).Id);
				}
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(5804889u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Monitorable, "Could not get the local psi service application. Exception was {0}", ex.Message);
			return false;
		}
		return true;
	}

	protected virtual bool TryCreateExecProcess(Guid psiserviceAppId, int waitHandleIndex, out IExecProcess execProcess)
	{
		execProcess = null;
		SPFarm farmObject = null;
		if (!PSUtility.BlockingGetFarmObject(() => _stopSignal.WaitOne(TimeSpan.FromMinutes(1.0)), (object data) => SPFarm.Local, null, "SPFarm.Local", out farmObject))
		{
			return false;
		}
		PsiServiceApplication sa = (PsiServiceApplication)(object)farmObject.GetObject(psiserviceAppId);
		execProcess = new ExecProcess(_serviceName, _execPath, sa, waitHandleIndex);
		return true;
	}

	protected virtual void RegisterForFarmConfigChangeEvents()
	{
		FarmChangeEvents.RegisterForObjectChanged(_receiverName, OnFarmConfigurationChange);
		FarmChangeEvents.RegisterForObjectCreated(_receiverName, OnFarmConfigurationChange);
		FarmChangeEvents.RegisterForObjectDeleted(_receiverName, OnFarmConfigurationChange);
	}

	protected virtual bool WaitOnExecWaitHandles(WaitHandle[] execWaitHandles, TimeSpan refreshSSPListCheckInterval, bool exitContext, out int signaledHandleIndex)
	{
		return WaitMany.WaitAny(execWaitHandles, refreshSSPListCheckInterval, exitContext: true, out signaledHandleIndex);
	}

	protected virtual bool CanRefreshSSPList()
	{
		if (LastObjectUpdate > _lastRefresh)
		{
			return DateTime.UtcNow > _lastRefresh + _refreshSSPListInterval;
		}
		return false;
	}

	protected virtual TimeSpan GetProcessWatcherRestartPeriod()
	{
		return TimeSpan.FromMinutes(1.0);
	}

	private void OnFarmConfigurationChange(Guid objectId, SPPersistedObjectChangeEvent changeEvent)
	{
		LastObjectUpdate = DateTime.UtcNow;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				PSUtility.SafeDispose(ref _stopSignal);
				PSUtility.SafeDispose(ref _watcherWatcherSignal);
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
