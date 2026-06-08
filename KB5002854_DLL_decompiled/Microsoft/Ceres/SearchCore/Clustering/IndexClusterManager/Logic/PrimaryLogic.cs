using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.Logic;

internal static class PrimaryLogic
{
	private enum ElectionFlag
	{
		Default,
		IgnoreEmpty
	}

	internal static IReadOnlyDictionary<string, ClusterMemberState> GetDontLeaveBehindPrimaryCandidates(this IndexClusterState state)
	{
		return (from s in Verify.NotNullRef<IndexClusterState>(state)
			where !state.ReplicationState.PermittedLeaveBehindMembers.Contains(s.Key)
			select s).ToDictionary((KeyValuePair<string, ClusterMemberState> s) => s.Key, (KeyValuePair<string, ClusterMemberState> s) => s.Value);
	}

	internal static bool HasMultiplePrimaries(this IndexClusterState state)
	{
		return Verify.NotNullRef<IndexClusterState>(state).GetPrimaries().Count() >= 2;
	}

	internal static string SingleAgreedPrimary(this IndexClusterState state)
	{
		IEnumerable<KeyValuePair<string, ClusterMemberState>> primaries = Verify.NotNullRef<IndexClusterState>(state).GetPrimaries();
		string singlePrimary = ((primaries.Count() == 1) ? primaries.First().Key : null);
		if (singlePrimary != null && state.All((KeyValuePair<string, ClusterMemberState> s) => s.Value.Primary == singlePrimary))
		{
			return singlePrimary;
		}
		return null;
	}

	internal static string SingleAgreedPreferredPrimary(this IndexClusterState state, ILogMessageBuilder log)
	{
		string text = Verify.NotNullRef<IndexClusterState>(state).SingleAgreedPrimary();
		if (text != null)
		{
			string text2 = state.GetDontLeaveBehindPrimaryCandidates().ElectPrimary(ElectionFlag.Default, text);
			if (text2 != null && text2 == text)
			{
				return text2;
			}
			if (text2 == null)
			{
				log.Format("SingleAgreedPreferredPrimary", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\Logic\\PrimaryLogic.cs", 52).Add("Agreed primary {0} is not a primary candidate any longer.", new object[1] { text });
			}
			else
			{
				log.Format("SingleAgreedPreferredPrimary", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\Logic\\PrimaryLogic.cs", 56).Add("Agreed primary {0} is not preferred as primary.", new object[1] { text });
			}
		}
		else
		{
			log.Format("SingleAgreedPreferredPrimary", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\Logic\\PrimaryLogic.cs", 61).Add("Members do not agree on a primary. Members used as primary: [{0}].", new object[1] { string.Join(", ", from v in state.GetPrimaries()
				select v.Key) });
		}
		return null;
	}

	internal static string PreferredPrimary(this IndexClusterState state, Dictionary<string, DateTime> excludedCandidates = null)
	{
		if (excludedCandidates != null && excludedCandidates.Any())
		{
			string text = (Verify.NotNullRef<IndexClusterState>(state).HasStateFromAllMembers ? (state.GetDontLeaveBehindPrimaryCandidates().ElectPrimary(ElectionFlag.IgnoreEmpty, null, excludedCandidates) ?? state.ElectPrimary(ElectionFlag.Default, null, excludedCandidates)) : state.GetDontLeaveBehindPrimaryCandidates().ElectPrimary(ElectionFlag.IgnoreEmpty, null, excludedCandidates));
			if (text != null)
			{
				return text;
			}
		}
		return Verify.NotNullRef<IndexClusterState>(state).HasStateFromAllMembers ? (state.GetDontLeaveBehindPrimaryCandidates().ElectPrimary(ElectionFlag.IgnoreEmpty) ?? state.ElectPrimary()) : state.GetDontLeaveBehindPrimaryCandidates().ElectPrimary(ElectionFlag.IgnoreEmpty);
	}

	internal static IEnumerable<KeyValuePair<string, ClusterMemberState>> GetPrimaries(this IEnumerable<KeyValuePair<string, ClusterMemberState>> state)
	{
		return state.Where((KeyValuePair<string, ClusterMemberState> m) => m.Value.Primary == m.Key);
	}

	private static string ElectPrimary(this IEnumerable<KeyValuePair<string, ClusterMemberState>> candidates, ElectionFlag flag = ElectionFlag.Default, string preferredCandidate = null, Dictionary<string, DateTime> excludedCandidates = null)
	{
		string text = null;
		long num = long.MinValue;
		foreach (KeyValuePair<string, ClusterMemberState> item in candidates.Where((KeyValuePair<string, ClusterMemberState> m) => m.Value.IsPrimaryCandidate()))
		{
			if (item.Value.State.LastGenerationCompleted >= num && (item.Value.State.LastGenerationCompleted != num || preferredCandidate == null || !(text == preferredCandidate)) && (excludedCandidates == null || Cluster.IsPreferredAsPrimary(excludedCandidates, item.Key)))
			{
				text = item.Key;
				num = item.Value.State.LastGenerationCompleted;
			}
		}
		if (flag == ElectionFlag.IgnoreEmpty && num < 0)
		{
			return null;
		}
		return text;
	}

	internal static bool IsPrimaryCandidate(this ClusterMemberState state)
	{
		if (!state.IsInvalid)
		{
			return !state.IsSeeding;
		}
		return false;
	}
}
