using System;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal class DefaultClusterStateWorkerManager : IClusterStateWorkerManager
{
	private readonly LogContext log = new LogContext(typeof(DefaultClusterStateWorkerManager));

	private IThreadManager threadManager;

	private bool customTimeouts;

	private TimeSpan sleepTime;

	private TimeSpan waitForSeedingStarted;

	private TimeSpan waitForSeedingEnded;

	private ClusterStateWorker clusterStateWorker;

	private IClusteringPolicy clusteringPolicy;

	public IThreadManager ThreadManager
	{
		get
		{
			return threadManager;
		}
		set
		{
			threadManager = value;
		}
	}

	public void SetWorkerTimeOuts(TimeSpan newSleepTime, TimeSpan newWaitForSeedingStarted, TimeSpan newWaitForSeedingEnded)
	{
		customTimeouts = true;
		sleepTime = newSleepTime;
		waitForSeedingStarted = newWaitForSeedingStarted;
		waitForSeedingEnded = newWaitForSeedingEnded;
		if (clusterStateWorker != null)
		{
			clusterStateWorker.SetSleepTime(newSleepTime);
		}
		if (clusteringPolicy != null)
		{
			clusteringPolicy.SetSeedingTimeOuts(newWaitForSeedingStarted, newWaitForSeedingEnded);
		}
	}

	public void Start(IClusteringPolicy policy)
	{
		clusterStateWorker = new ClusterStateWorker(policy);
		clusteringPolicy = policy;
		if (customTimeouts)
		{
			clusterStateWorker.SetSleepTime(sleepTime);
			clusteringPolicy.SetSeedingTimeOuts(waitForSeedingStarted, waitForSeedingEnded);
		}
		threadManager.StartWorker((IWorker)(object)clusterStateWorker);
	}

	public bool IsRunning()
	{
		return clusterStateWorker != null;
	}

	public Action Stop()
	{
		((AbstractWorker)clusterStateWorker).InitiateStop();
		ClusterStateWorker worker = clusterStateWorker;
		clusterStateWorker = null;
		return delegate
		{
			if (!((AbstractWorker)worker).JoinWorker(30000))
			{
				ULS.SendTraceTag(4259983u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Timeout while waiting for cluster worker", new object[0]));
			}
		};
	}

	public void Wake()
	{
		((AbstractWorker)clusterStateWorker).Wake();
	}
}
