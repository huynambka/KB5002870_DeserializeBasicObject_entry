using System;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal interface IClusteringPolicy
{
	void PollClustersAndPushUpdates();

	void SetSeedingTimeOuts(TimeSpan waitForSeedingStarted, TimeSpan waitForSeedingEnded);
}
