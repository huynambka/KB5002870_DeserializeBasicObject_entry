using System;
using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;

internal sealed class ClusterStateMap
{
	private readonly IDictionary<ClusterId, IndexClusterState> states = new Dictionary<ClusterId, IndexClusterState>();

	internal IndexClusterState Add(ClusterId id, IndexClusterState state)
	{
		if (states.ContainsKey(Verify.NotNull<ClusterId>(id)))
		{
			throw new ArgumentException(string.Concat("Cluster ", id, " is already added."));
		}
		states.Add(id, Verify.NotNull<IndexClusterState>(state));
		return state;
	}

	internal IndexClusterState GetIfExisting(ClusterId id)
	{
		if (!states.TryGetValue(Verify.NotNull<ClusterId>(id), out var value))
		{
			return null;
		}
		return value;
	}

	internal bool ContainsKey(ClusterId key)
	{
		return states.ContainsKey(Verify.NotNull<ClusterId>(key));
	}
}
