using System;
using Microsoft.Ceres.Common.Concurrent;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal interface IClusterStateWorkerManager
{
	IThreadManager ThreadManager { get; set; }

	void SetWorkerTimeOuts(TimeSpan newSleepTime, TimeSpan newWaitForSeedingStarted, TimeSpan newWaitForSeedingEnded);

	void Start(IClusteringPolicy clusteringPolicy);

	bool IsRunning();

	Action Stop();

	void Wake();
}
