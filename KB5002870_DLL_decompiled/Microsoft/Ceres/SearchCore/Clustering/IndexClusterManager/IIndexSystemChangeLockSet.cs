using System;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal interface IIndexSystemChangeLockSet
{
	void AquireLockAndRun(string indexSystemName, Action onSuccessfulLock, Action onFailedLock = null);
}
