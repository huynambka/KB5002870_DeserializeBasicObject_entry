using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.Logic;

internal static class InvalidateMemberLogic
{
	internal static string GetWorstInvalidationCandidate(this IndexClusterState state)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		Verify.NotNullRef<IndexClusterState>(state);
		string result = null;
		FailureCode val = new FailureCode((Severity)255);
		foreach (KeyValuePair<string, ClusterMemberState> item in state.Where((KeyValuePair<string, ClusterMemberState> m) => CanBeInvalidated(m.Value)))
		{
			if (item.Value.WorstIssueReported.MoreCriticalThan(val))
			{
				result = item.Key;
				val = item.Value.WorstIssueReported;
			}
		}
		return result;
	}

	internal static bool SeedingSourceAvailable(this IReadOnlyDictionary<string, ClusterMemberState> state)
	{
		Verify.NotNullRef<IReadOnlyDictionary<string, ClusterMemberState>>(state);
		return state.Any((KeyValuePair<string, ClusterMemberState> m) => CanBeInvalidated(m.Value));
	}

	internal static IReadOnlyDictionary<string, ClusterMemberState> Without(this IReadOnlyDictionary<string, ClusterMemberState> state, string memberName)
	{
		Verify.NotNullRef<IReadOnlyDictionary<string, ClusterMemberState>>(state);
		Verify.NotNull<string>(memberName);
		return state.Where((KeyValuePair<string, ClusterMemberState> m) => m.Key != memberName).ToDictionary((KeyValuePair<string, ClusterMemberState> p) => p.Key, (KeyValuePair<string, ClusterMemberState> p) => p.Value);
	}

	private static bool CanBeInvalidated(ClusterMemberState state)
	{
		if (!state.IsInvalid)
		{
			return !state.IsSeeding;
		}
		return false;
	}
}
