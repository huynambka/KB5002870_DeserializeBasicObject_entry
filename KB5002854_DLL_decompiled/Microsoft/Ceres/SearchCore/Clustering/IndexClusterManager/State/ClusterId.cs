using System.Globalization;
using Microsoft.Ceres.Common.Utils;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;

internal sealed class ClusterId
{
	internal string IndexSystemName { get; private set; }

	internal string ClusterName { get; private set; }

	internal ClusterId(string indexSystemName, string clusterName)
	{
		IndexSystemName = Verify.NotNull<string>(indexSystemName);
		ClusterName = Verify.NotNull<string>(clusterName);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { ClusterName });
	}

	public override bool Equals(object obj)
	{
		if (obj is ClusterId clusterId && IndexSystemName.Equals(clusterId.IndexSystemName))
		{
			return ClusterName.Equals(clusterId.ClusterName);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return IndexSystemName.GetHashCode() ^ ClusterName.GetHashCode();
	}
}
