using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal class UlsClusterManagerTraceEvents : IClusterManagerTraceEvents
{
	public void MissingFaultTolerance(string description)
	{
		ULS.SendMappedEventTag(3547412u, (ULSEventBase)(object)ULSEvent.eventSearch_IndexFarmNotFaultTolerant, new object[2]
		{
			ULS.LogSourceName,
			description
		});
	}

	public void RegainedFaultTolerance()
	{
		ULS.SendMappedEventTag(3547413u, (ULSEventBase)(object)ULSEvent.eventSearch_IndexFarmNotFaultTolerantReset, new object[2]
		{
			ULS.LogSourceName,
			"Fault tolerance was restored."
		});
	}
}
