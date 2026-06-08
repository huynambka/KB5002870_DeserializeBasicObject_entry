using System;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class ClusterStateWorker : AbstractWorker
{
	private static readonly LogContext log = new LogContext(typeof(ClusterStateWorker));

	private TimeSpan sleepTime = TimeSpan.FromSeconds(10.0);

	private readonly IClusteringPolicy clusteringPolicy;

	public ClusterStateWorker(IClusteringPolicy clusteringPolicy)
		: base("ClusterStateWorker", true)
	{
		this.clusteringPolicy = clusteringPolicy;
	}

	internal void SetSleepTime(TimeSpan newSleepTime)
	{
		sleepTime = newSleepTime;
	}

	protected override void DoWorkIteration()
	{
		try
		{
			clusteringPolicy.PollClustersAndPushUpdates();
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (ThreadInterruptedException ex3)
		{
			throw Extensions.PreserveStackTrace((Exception)ex3);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(2397959u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Uncaught exception in cluster state worker, retrying.", ex4));
		}
		((AbstractWorker)this).Sleep((int)sleepTime.TotalMilliseconds);
	}
}
