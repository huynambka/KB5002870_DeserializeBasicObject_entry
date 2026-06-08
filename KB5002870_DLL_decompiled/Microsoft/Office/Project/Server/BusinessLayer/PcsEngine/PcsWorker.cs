using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal sealed class PcsWorker : IDisposable
{
	public delegate void OnClosedHandler(PcsWorkerInfo workerInfo);

	internal enum EngineVersionOption
	{
		Unspecified,
		Latest,
		Stable
	}

	internal enum TimeoutType
	{
		NoTimeout,
		TimeoutWithRecovery,
		TimeoutWithoutRecovery
	}

	internal const int c_creatingProcessTimeout = 15000;

	private const int c_waitForProcessExistTimeout = 10000;

	private const int c_waitToDeleteCacheDirectrory = 5000;

	private readonly Guid _workerId;

	private Guid m_siteUid;

	private PcsPort m_pcsPort;

	private readonly DateTime m_createdDateTime = DateTime.UtcNow;

	private PcsWorkerInfo m_workerInfo;

	private WorkerProcess m_process;

	private IWorkerChannelFactory _channelFactory;

	private IPCSPipe _workerProxy;

	private bool m_fReady;

	private CalcServiceManager m_calcServiceManager;

	private EventWaitHandle m_readyProcessHandle = new EventWaitHandle(initialState: false, EventResetMode.ManualReset);

	private bool _disposed;

	public bool ReadyToAcceptCall
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorker");
			if (!m_fReady)
			{
				m_readyProcessHandle.WaitOne(TimeSpan.FromMilliseconds(15000.0), exitContext: false);
			}
			return m_fReady;
		}
		private set
		{
			m_fReady = value;
			m_readyProcessHandle.Set();
		}
	}

	private PcsOptions PcsOptions => m_calcServiceManager.PcsOptions;

	public PcsPort Port => m_pcsPort;

	public Guid WorkerId => _workerId;

	public Guid SiteUid => m_siteUid;

	public WorkerProcess Process
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorker");
			return m_process;
		}
	}

	public DateTime CreatedDateTime => m_createdDateTime;

	public IPCSPipe Pipe
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorker");
			ThrowIfNotReady();
			return _workerProxy;
		}
	}

	public event OnClosedHandler OnClosed;

	private PcsWorker(CalcServiceManager calcServiceManager, Guid workerGuid, WorkerProcess process, PcsPort port, Guid siteId)
	{
		m_calcServiceManager = calcServiceManager;
		_workerId = workerGuid;
		m_siteUid = siteId;
		m_process = process;
		m_pcsPort = port;
		m_fReady = false;
	}

	public override string ToString()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorker");
		return $"[id]:{WorkerId}, [Process Id]:{Process.Id}, [Port]:{Port.Id}, [SiteId]:{SiteUid}";
	}

	public static PcsWorker CreateWorker(CalcServiceManager calcServiceManager, Guid siteId)
	{
		return new PcsWorker(calcServiceManager, PSUtility.NewSequentialUid(), new WorkerProcess(), new PcsPort(65535), siteId);
	}

	private void CreateProcess(string appServerHostExe, string workingDir, string arguments)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("PcsWorker-CreateProcess", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				m_readyProcessHandle.Reset();
				if (m_process == null)
				{
					throw new PcsManagerException("Cannot start worker with a null process");
				}
				m_process.ProcessUid = WorkerId;
				m_process.CurrentDirectory = workingDir;
				m_process.FileName = Path.Combine(workingDir, Path.GetFileName(appServerHostExe));
				m_process.Arguments = arguments;
				m_process.SetOutputDataReceivedHandler(Process_OutputDataReceived);
				m_process.Start();
				m_process.EnableRaisingEvents = true;
				m_process.SetExitedEvent(Process_Exited);
				if (!ReadyToAcceptCall)
				{
					ULS.SendTraceTag(18634517u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "PcsWorker: Creating Process timeout, worker id = {0}", WorkerId);
					throw new WorkerLoadFailedException("PcsWorker CreateProcess timeout", PSErrorID.ProjectPCSWorkerLoadFailed);
				}
				if (_workerProxy.GetWorkerStatus(ULS.CorrelationGetVisibleID()) != WorkerStatus.Alive)
				{
					ULS.SendTraceTag(18634518u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "PcsWorker: Worker not alive. worker id = {0}", WorkerId);
					throw new WorkerLoadFailedException("PcsWorker Process not alive", PSErrorID.ProjectPCSWorkerLoadFailed);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(307539u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "PcsWorker.CreateProcess failed to create worker due to: {0}", ex);
			throw;
		}
	}

	private void Process_Exited(int processId)
	{
		try
		{
			ULS.SendTraceTag(541128u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Process[{0}] has exited on worker {1} for project {2}", processId, WorkerId, (m_workerInfo == null) ? Guid.Empty : m_workerInfo.ProjGuid);
			if (m_workerInfo != null)
			{
				this.OnClosed(m_workerInfo);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680399u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Exception occured when receiving Process Exited event: {0}", ex);
		}
	}

	private bool Process_OutputDataReceived(string data)
	{
		if (m_fReady)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(data))
		{
			string[] array = data.Split('\n');
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!text.StartsWith("SUCCESS"))
				{
					continue;
				}
				try
				{
					string[] array3 = text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
					if (array3.Length < 5 || string.IsNullOrEmpty(array3[4]))
					{
						ULS.SendTraceTag(541129u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Unable to read Worker output port number: {0}", data);
						return false;
					}
					Port.Id = int.Parse(array3[4], CultureInfo.InvariantCulture);
					_channelFactory = new WorkerChannelFactory(_workerId, m_pcsPort, m_calcServiceManager.PcsOptions.ResponseSizeLimits, m_calcServiceManager.PcsOptions.RequestTimeLimits);
					_workerProxy = new WorkerProxy(_channelFactory);
					ReadyToAcceptCall = true;
					ULS.SendTraceTag(307537u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Create Process successfully created Worker on port {0}", m_pcsPort.Id);
				}
				catch (Exception ex)
				{
					if (ex is ArgumentNullException || ex is FormatException || ex is OverflowException)
					{
						ULS.SendTraceTag(307538u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Worker is not returning correct pipe address");
						return false;
					}
					throw;
				}
				finally
				{
					m_process.StopReadingOutput();
				}
				return true;
			}
		}
		return false;
	}

	public static bool ForceKillProcess(WorkerProcess process)
	{
		bool result = true;
		if (process != null && !process.HasExited)
		{
			ULS.SendTraceTag(307540u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Terminating worker with ProcessId={0}, thread={1}", process.Id, Thread.CurrentThread.GetHashCode());
			int id = process.Id;
			try
			{
				process.Kill();
				result = process.WaitForExit(1000);
			}
			catch (Win32Exception ex)
			{
				ULS.SendTraceTag(3725453u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Process with ProcessId={0} could not be terminated, Exception: {1}", id, ex.Message);
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(3725454u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Process with ProcessId={0} caused Exception: {1}", id, ex2.Message);
			}
		}
		return result;
	}

	public void Start(EngineVersionOption version = EngineVersionOption.Unspecified)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorker");
		try
		{
			string text = version switch
			{
				EngineVersionOption.Latest => PcsOptions.LatestSchedulingEngineProcessPath, 
				EngineVersionOption.Stable => PcsOptions.StableSchedulingEngineProcessPath, 
				_ => PcsOptions.SchedulingEngineProcessPath, 
			};
			string text2 = $"{WorkerId}";
			CreateProcess(PcsOptions.SchedulingEngineProcessExe, text, text2);
			ULS.SendTraceTag(307542u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "PcsWorker Id:'{0}' with worker process being started from: {1}, Arguments: {2}, Directory: {3}", WorkerId, PcsOptions.SchedulingEngineProcessExe, text2, text);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(307543u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "PcsWorker:{0} process creation failed Exception: {1}", WorkerId, ex);
			throw;
		}
	}

	public void CloseProcess()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorker");
		try
		{
			bool flag = false;
			try
			{
				ULS.SendTraceTag(307544u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "PcsWorker:CloseProcess worker: {0}", ToString());
				if (m_pcsPort != null && m_pcsPort.IsValid)
				{
					Pipe.Close(ULS.CorrelationGetVisibleID());
					if (m_process != null)
					{
						flag = m_process.WaitForExit(10000);
					}
				}
			}
			finally
			{
				if (!flag && m_process != null)
				{
					ULS.SendTraceTag(1422108u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "PcsWorker CloseProcess: Worker {0} appears to have stopped responding, using force Kill to close", ToString());
					if (!ForceKillProcess(m_process))
					{
						ULS.SendTraceTag(5306062u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "PcsWorker CloseProcess: Even force Kill wasn't able to remove the Worker {0}", ToString());
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(307546u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "CloseProcess unhandled exception: {0}", ex);
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
		}
	}

	public WorkerStatus GetWorkerStatus()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorker");
		ThrowIfNotReady();
		try
		{
			return Pipe.GetWorkerStatus(ULS.CorrelationGetVisibleID());
		}
		catch (CommunicationException)
		{
			ULS.SendTraceTag(2122259u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Can't connect to worker:'{0}' on port:{1}", WorkerId, Port.Id);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2122260u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Worker:'{0}', communicating on port:'{1}' is not alive, Error: {2}", WorkerId, Port.Id, ex2);
			throw;
		}
		return WorkerStatus.Dead;
	}

	internal static TimeoutType DoesRecoveryInfoExists(string CacheStoreDirectory, Guid ProjUid, out DateTime creationTime)
	{
		ULS.SendTraceTag(1644318u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Checking if recovery data exists for project {0} at {1}", ProjUid, CacheStoreDirectory);
		creationTime = DateTime.MaxValue;
		DirectoryInfo directoryInfo = new DirectoryInfo(CacheStoreDirectory);
		if (!directoryInfo.Exists)
		{
			ULS.SendTraceTag(1422109u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "CacheStore directory= '{0}' doesn't exist ", CacheStoreDirectory);
			return TimeoutType.NoTimeout;
		}
		FileInfo fileInfo = new FileInfo(Path.Combine(CacheStoreDirectory, string.Format("{{{0}}}.recover", ProjUid.ToString("D", CultureInfo.InvariantCulture))));
		TimeoutType timeoutType;
		if (fileInfo.Exists)
		{
			creationTime = fileInfo.CreationTime;
			timeoutType = TimeoutType.TimeoutWithRecovery;
		}
		else
		{
			fileInfo = new FileInfo(Path.Combine(CacheStoreDirectory, string.Format("{{{0}}}.norecover", ProjUid.ToString("D", CultureInfo.InvariantCulture))));
			timeoutType = (fileInfo.Exists ? TimeoutType.TimeoutWithoutRecovery : TimeoutType.NoTimeout);
		}
		ULS.SendTraceTag(1644319u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "DoesRecoveryInfoExists for project {0} at folder {1} returned {2} with time {3}", ProjUid, CacheStoreDirectory, timeoutType, creationTime);
		return timeoutType;
	}

	internal static void DeleteWorkerCache(string localCacheStoreDirectory)
	{
		bool flag = false;
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(localCacheStoreDirectory);
			if (directoryInfo.Exists)
			{
				directoryInfo.Delete(recursive: true);
				flag = true;
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(1422112u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Could not access Directory= '{0}' with error={1}", localCacheStoreDirectory, ex);
		}
		catch (IOException ex2)
		{
			ULS.SendTraceTag(1422113u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Error {0} encountered while trying to delete Directory= '{1}'", ex2, localCacheStoreDirectory);
		}
		finally
		{
			if (!flag)
			{
				Thread.Sleep(5000);
				DirectoryInfo directoryInfo2 = new DirectoryInfo(localCacheStoreDirectory);
				if (directoryInfo2.Exists)
				{
					try
					{
						directoryInfo2.Delete(recursive: true);
						ULS.SendTraceTag(1422114u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Retrying to delete Directory= '{0}' was successful...", localCacheStoreDirectory);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(1422115u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Retrying to delete Directory= '{0}' was unsuccessful with error={1}...", localCacheStoreDirectory, ex3);
					}
				}
			}
		}
	}

	internal void SetWorkerInfo(PcsWorkerInfo pcsActiveWorker)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorker");
		ThrowIfNotReady();
		if (pcsActiveWorker == null)
		{
			throw new ArgumentNullException("pcsActiveWorker", "cannot assign a null active worker info to the worker process");
		}
		m_workerInfo = pcsActiveWorker;
		m_siteUid = pcsActiveWorker.SiteGuid;
		ULS.SendTraceTag(2409742u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "worker with pid {0} assigned to worker id {1} for project id {2}", m_process.Id, pcsActiveWorker.WorkerGuid, pcsActiveWorker.ProjGuid);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				PSUtility.SafeDispose(ref m_readyProcessHandle);
				PSUtility.SafeDispose(ref m_process);
				PSUtility.SafeDispose(ref _channelFactory);
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void ThrowIfNotReady()
	{
		if (!m_fReady)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "PcsWorker {0} was not initialized", new object[1] { _workerId });
			throw new PcsManagerException(message);
		}
	}
}
