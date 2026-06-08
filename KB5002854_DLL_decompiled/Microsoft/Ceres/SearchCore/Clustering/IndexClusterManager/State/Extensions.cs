using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;

internal static class Extensions
{
	internal static ClusterId GetId(this Cluster cluster)
	{
		Verify.NotNullRef<Cluster>(cluster);
		return new ClusterId(cluster.IndexSystemName, cluster.ClusterName);
	}
}
