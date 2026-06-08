using System;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal sealed class PcsProcessWatcher : DisposeBase
{
	private PcsTaskWorker m_timeoutCheckWorkerTask;

	private PcsPeriodicTask m_timeoutCheckThreadTimer;

	private readonly PcsAppPool m_appPool;

	private readonly CalcServiceManager m_calcServiceManager;

	private PcsOptions PcsOptions => m_calcServiceManager.PcsOptions;

	internal PcsProcessWatcher(PcsAppPool appPool, CalcServiceManager calcServiceManager)
	{
		PcsUtility.ValidateArgument(appPool, "appPool");
		m_appPool = appPool;
		m_calcServiceManager = calcServiceManager;
	}

	internal void StartTimerJobs()
	{
		ULS.SendTraceTag(307489u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "ProcessManager starting PeriodicTask to clean orphan and timeout workers with this wake up period: {0}", PcsOptions.PingTimeoutInMilliseconds);
		m_timeoutCheckThreadTimer = new PcsPeriodicTask("PcsProcessWatcher:EnsureWorkersTimeout", EnsureWorkersTimeout, TimeSpan.FromMilliseconds(PcsOptions.PingTimeoutInMilliseconds), fStartImmediately: false);
		m_timeoutCheckWorkerTask = new PcsTaskWorker(EnsureWorkerTimeoutTask);
	}

	internal void StopTimerJobs()
	{
		ULS.SendTraceTag(4575815u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "ProcessManager stopping Periodic Timer Tasks relating to checking timeout workers");
		m_timeoutCheckThreadTimer.Stop();
		m_timeoutCheckWorkerTask.Stop();
	}

	public void EnsureWorkersTimeout()
	{
		m_timeoutCheckWorkerTask.OnEvent();
	}

	private void EnsureWorkerTimeoutTask()
	{
		m_appPool.CleanUpWorkersBeingCreated();
		m_appPool.CheckTimedOutWorkers();
	}

	protected sealed override void DisposeManaged()
	{
		DisposeBase.DisposeMember(ref m_timeoutCheckWorkerTask);
		DisposeBase.DisposeMember(ref m_timeoutCheckThreadTimer);
	}

	protected sealed override void DisposeUnmanaged()
	{
	}
}
