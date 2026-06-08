using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal class PcsWorkerInfo : IDisposable
{
	private SafeCallbackManager _safeCallbackManager = new SafeCallbackManager();

	private Guid _workerId;

	private Guid _siteId;

	private Guid _serverId;

	private Guid _projectId;

	private Guid _userId;

	private Guid _trackingId;

	private int _port;

	private int _processId;

	private PcsWorker _pcsWorker;

	private string _localCacheFolder;

	private object _loadLock = new object();

	private bool _disposed;

	internal Guid WorkerGuid => _workerId;

	internal Guid SiteGuid => _siteId;

	internal Guid ServerUid => _serverId;

	internal Guid ProjGuid => _projectId;

	internal Guid UserGuid => _userId;

	internal Guid TrackingGuid => _trackingId;

	internal int Port => _port;

	internal int ProcessId => _processId;

	internal PcsWorker WorkerProcess
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorkerInfo");
			return _pcsWorker;
		}
	}

	internal string LocalCacheFolder => _localCacheFolder;

	internal bool LoadFailed { get; set; }

	internal PSErrorID LoadFailedError { get; set; }

	internal GetProjectDataInfo InitialViewSelectionGetProjectInfo { get; set; }

	internal ProjectOptions ProjectOptions { get; set; }

	internal PcsWorkerInfo()
	{
	}

	internal PcsWorkerInfo(Guid workerGuid, Guid siteUid, Guid serverUid, Guid projGuid, Guid userGuid, Guid trackingGuid, int port, int processId)
	{
		_workerId = workerGuid;
		_siteId = siteUid;
		_serverId = serverUid;
		_projectId = projGuid;
		_userId = userGuid;
		_trackingId = trackingGuid;
		_port = port;
		_processId = processId;
	}

	internal void AssignWorkerProcess(PcsWorker pcsWorker)
	{
		if (pcsWorker == null)
		{
			throw new ArgumentNullException("pcsWorker");
		}
		_pcsWorker = pcsWorker;
		pcsWorker.SetWorkerInfo(this);
	}

	public override string ToString()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorkerInfo");
		return $"Worker:[{WorkerGuid}] SiteId:[{SiteGuid}] EndPoint:[{ServerUid}] Project:[{ProjGuid}] User:[{UserGuid}] Tracking:[{TrackingGuid}] Port:[{Port}] PID:[{ProcessId}]";
	}

	internal PcsWorkerInfo Clone()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorkerInfo");
		return new PcsWorkerInfo(WorkerGuid, SiteGuid, ServerUid, ProjGuid, UserGuid, TrackingGuid, Port, ProcessId);
	}

	internal void SetAssignedRole(Guid trackingUid, Guid siteUid, Guid projectUid, Guid userUid, string cacheFolder)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorkerInfo");
		_trackingId = trackingUid;
		_siteId = siteUid;
		_projectId = projectUid;
		_userId = userUid;
		_localCacheFolder = cacheFolder;
		_pcsWorker.SetWorkerInfo(this);
	}

	internal void ReassignTrackingId(Guid trackingId)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorkerInfo");
		_trackingId = trackingId;
	}

	internal PcsWorkerData GetData()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorkerInfo");
		PcsWorkerData pcsWorkerData = new PcsWorkerData();
		pcsWorkerData.ServerUid = ServerUid;
		pcsWorkerData.Port = Port;
		pcsWorkerData.ProcessId = ProcessId;
		pcsWorkerData.ProjGuid = ProjGuid;
		pcsWorkerData.SiteGuid = SiteGuid;
		pcsWorkerData.TrackingGuid = TrackingGuid;
		pcsWorkerData.UserGuid = UserGuid;
		pcsWorkerData.WorkerGuid = WorkerGuid;
		return pcsWorkerData;
	}

	public void EnsureCloseWorker()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "PcsWorkerInfo");
		ULS.SendTraceTag(2421278u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Closing Worker='{0}'", WorkerGuid);
		if (_pcsWorker != null)
		{
			_pcsWorker.CloseProcess();
		}
	}

	internal void RunWithLoadLock(Action action)
	{
		ULS.SendTraceTag(35992285u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "RunWithLoadLock, before acquiring lock...");
		lock (_loadLock)
		{
			ULS.SendTraceTag(35992286u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "RunWithLoadLock, lock acquired before executing action...");
			action();
			ULS.SendTraceTag(35992287u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "RunWithLoadLock, lock acquired after executing action...");
		}
		ULS.SendTraceTag(35992288u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "RunWithLoadLock, lock released...");
	}

	public void SetWorkerTimeoutState()
	{
		_safeCallbackManager.RunCallbackAction(delegate
		{
			IPlatformContext context = ContextFactory.CreatePlatformContextForPCS(_siteId, (SPUrlZone)0);
			try
			{
				PcsUtility.RunActionWithIgnoreExceptionPredicate(delegate
				{
					context.Dal.Operational.Project.SetWorkerTimeoutState(ProjGuid, TrackingGuid);
				}, (Exception ex) => QueueUtils.IsSqlReadonlyOrConnectionError(ex));
			}
			finally
			{
				if (context != null)
				{
					context.Dispose();
				}
			}
		}, () => PcsUtility.GetSiteInactive(_siteId));
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is PcsWorkerInfo pcsWorkerInfo))
		{
			return false;
		}
		if (SiteGuid == pcsWorkerInfo.SiteGuid)
		{
			return ProjGuid == pcsWorkerInfo.ProjGuid;
		}
		return false;
	}

	public bool Equals(PcsWorkerInfo p)
	{
		if (p == null)
		{
			return false;
		}
		if (SiteGuid == p.SiteGuid)
		{
			return ProjGuid == p.ProjGuid;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return SiteGuid.GetHashCode() ^ ProjGuid.GetHashCode();
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				_safeCallbackManager.Dispose();
				PSUtility.SafeDispose(ref _pcsWorker);
				_pcsWorker = null;
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
