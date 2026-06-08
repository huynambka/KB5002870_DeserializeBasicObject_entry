using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.Logic;

internal static class ClusterReplicationStateLogic
{
	internal static IEnumerable<string> AllMembers(this ClusterReplicationStatus state)
	{
		Verify.NotNullRef<ClusterReplicationStatus>(state);
		return state.RequiredSynchronizationMembers.Union(state.PermittedLeaveBehindMembers);
	}

	internal static bool ContainsAll(this ClusterReplicationStatus replicationState, IEnumerable<string> members)
	{
		return members.All(new HashSet<string>(replicationState.AllMembers()).Contains);
	}

	internal static bool CompletelyDescribes(this ClusterReplicationStatus replicationState, IndexClusterState state)
	{
		Verify.NotNullRef<ClusterReplicationStatus>(replicationState);
		Verify.NotNull<IndexClusterState>(state);
		if (replicationState.AllMembers().Count() == state.HeardOfMemberCount)
		{
			return replicationState.ContainsAll(state.Keys);
		}
		return false;
	}

	internal static bool ConceptuallyEqual(this ClusterReplicationStatus state, ClusterReplicationStatus other)
	{
		if (state != null && other != null)
		{
			return state.Equals(other);
		}
		if (state == null || !state.AllMembers().Any())
		{
			if (other != null)
			{
				return !other.AllMembers().Any();
			}
			return true;
		}
		return false;
	}

	internal static ClusterReplicationStatus RemoveUnknown(this ClusterReplicationStatus state, IEnumerable<string> clusterMembers, ILogMessageBuilder log)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		Verify.NotNullRef<ClusterReplicationStatus>(state);
		Verify.NotNull<IEnumerable<string>>(clusterMembers);
		Verify.NotNull<ILogMessageBuilder>(log);
		IEnumerable<string> enumerable = state.AllMembers().Except(clusterMembers);
		if (enumerable.Any())
		{
			log.Format("RemoveUnknown", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\Logic\\ClusterReplicationStateLogic.cs", 58).Add("Removing unknown members [{0}] from replication state.", new object[1] { string.Join(",", enumerable) });
			return new ClusterReplicationStatus((IList<string>)new List<string>(state.RequiredSynchronizationMembers.Intersect(clusterMembers)), (IList<string>)new List<string>(state.PermittedLeaveBehindMembers.Intersect(clusterMembers)));
		}
		log.Add("All members known.", "RemoveUnknown", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\Logic\\ClusterReplicationStateLogic.cs", 64);
		return state;
	}

	internal static ClusterReplicationStatus AddMissing(this ClusterReplicationStatus replicationState, IndexClusterState state, ILogMessageBuilder log)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		Verify.NotNullRef<ClusterReplicationStatus>(replicationState);
		Verify.NotNull<IndexClusterState>(state);
		Verify.NotNull<ILogMessageBuilder>(log);
		IEnumerable<string> enumerable = state.Keys.Except(replicationState.AllMembers());
		if (enumerable.Any())
		{
			if (!replicationState.AllMembers().Any())
			{
				log.Add("Creating initial replication state.", "AddMissing", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\Logic\\ClusterReplicationStateLogic.cs", 81);
				return new ClusterReplicationStatus((IList<string>)state.Keys.ToList(), (IList<string>)state.Keys.Except(new string[1] { state.Keys.First() }).ToList());
			}
			log.Format("AddMissing", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\Logic\\ClusterReplicationStateLogic.cs", 87).Add("Adding missing members [{0}] to replication state.", new object[1] { string.Join(",", enumerable) });
			IList<string> list = new List<string>(replicationState.PermittedLeaveBehindMembers);
			CollectionUtils.AddAll<string, string>((ICollection<string>)list, enumerable);
			return new ClusterReplicationStatus(replicationState.RequiredSynchronizationMembers, list);
		}
		if (!replicationState.CompletelyDescribes(state))
		{
			log.Add("No information retrieved for missing members.", "AddMissing", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\Logic\\ClusterReplicationStateLogic.cs", 99);
		}
		return replicationState;
	}

	internal static bool AllowsPrimary(this ClusterReplicationStatus replicationState, string primary)
	{
		Verify.NotNullRef<ClusterReplicationStatus>(replicationState);
		Verify.NotNull<string>(primary);
		if (replicationState.RequiredSynchronizationMembers.Contains(primary) && !replicationState.PermittedLeaveBehindMembers.Contains(primary))
		{
			return replicationState.AllButPrimaryLeftBehind(primary);
		}
		return false;
	}

	internal static ClusterReplicationStatus LeaveBehindMembersWithGenerationLessThan(this ClusterReplicationStatus replicationState, IndexClusterState state, long generationCount)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		Verify.NotNullRef<ClusterReplicationStatus>(replicationState);
		Verify.NotNull<IndexClusterState>(state);
		List<string> list = new List<string>(replicationState.RequiredSynchronizationMembers);
		List<string> list2 = new List<string>(replicationState.PermittedLeaveBehindMembers);
		foreach (string requiredSynchronizationMember in replicationState.RequiredSynchronizationMembers)
		{
			if (state.TryGetValue(requiredSynchronizationMember, out var value) && value.LastGenerationCompleted < generationCount)
			{
				list.Remove(requiredSynchronizationMember);
				if (!list2.Contains(requiredSynchronizationMember))
				{
					list2.Add(requiredSynchronizationMember);
				}
			}
		}
		return new ClusterReplicationStatus((IList<string>)list, (IList<string>)list2);
	}

	internal static ClusterReplicationStatus PromoteAndLeaveBehindRest(this ClusterReplicationStatus replicationState, string primary)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		Verify.NotNullRef<ClusterReplicationStatus>(replicationState);
		Verify.NotNull<string>(primary);
		return new ClusterReplicationStatus((IList<string>)replicationState.RequiredSynchronizationMembers.Union(new string[1] { primary }).ToList(), (IList<string>)replicationState.AllMembers().Except(new string[1] { primary }).ToList());
	}

	internal static ClusterReplicationStatus WithdrawPermitsForLeaveBehind(this ClusterReplicationStatus replicationState, IEnumerable<string> membersToWithdrawPermits)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		Verify.NotNullRef<ClusterReplicationStatus>(replicationState);
		return new ClusterReplicationStatus(replicationState.RequiredSynchronizationMembers, (IList<string>)replicationState.PermittedLeaveBehindMembers.Except(membersToWithdrawPermits).ToList());
	}

	internal static string CompactToString(this ClusterReplicationStatus state)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (state.RequiredSynchronizationMembers.Count > 0)
		{
			stringBuilder.AppendFormat("in sync {0}", string.Join(", ", state.RequiredSynchronizationMembers));
		}
		else
		{
			stringBuilder.Append("none in sync");
		}
		if (state.PermittedLeaveBehindMembers.Count > 0)
		{
			stringBuilder.AppendFormat("; leave behind {0}", string.Join(", ", state.PermittedLeaveBehindMembers));
		}
		else
		{
			stringBuilder.Append("; none left behind");
		}
		return stringBuilder.ToString();
	}

	private static bool AllButPrimaryLeftBehind(this ClusterReplicationStatus replicationState, string primary)
	{
		return EnumerableHelper.IsUnorderedEqual<string>(replicationState.AllMembers(), replicationState.PermittedLeaveBehindMembers.Concat(new string[1] { primary }));
	}
}
