namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal interface IClusterManagerTraceEvents
{
	void MissingFaultTolerance(string description);

	void RegainedFaultTolerance();
}
