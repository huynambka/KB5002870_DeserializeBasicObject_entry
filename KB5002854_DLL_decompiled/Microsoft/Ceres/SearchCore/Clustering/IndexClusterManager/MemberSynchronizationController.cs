using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Clustering;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.Logic;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.Util;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.IndexController;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class MemberSynchronizationController
{
	private readonly IClusterReplicationStatusStorage replicationStatusStore;

	private readonly string leaveBehindExcludedKillSwitchLabel = "Leave behind excluded index components";

	private readonly string leaveBehindExcludedKillswitchDate = "2018-03-22";

	private readonly Guid leaveBehindExcludedKillswitch = new Guid("EB0B3F29-AFE4-4B14-89AB-AFB32121B9FB");

	public MemberSynchronizationController(IClusterReplicationStatusStorage replicationStatusStore)
	{
		this.replicationStatusStore = replicationStatusStore;
	}

	public MemberSynchronizationData GetPrimarySynchronizationState(Cluster cluster, IndexClusterState indexClusterState)
	{
		if (!string.IsNullOrEmpty(cluster.Primary) && indexClusterState.TryGetValue(cluster.Primary, out var value) && value != null)
		{
			return value.State.MemberSynchronizationData;
		}
		return null;
	}

	public bool LeaveBehindInvalid(Cluster cluster, IndexClusterState indexClusterState, ILogMessageBuilder logAppender)
	{
		ClusterReplicationStateBuilder clusterReplicationStateBuilder = new ClusterReplicationStateBuilder(cluster.ReplicationStatus, logAppender);
		ILookup<string, string> lookup = cluster.ReplicationStatus.AllMembers().ToLookup((string m) => m);
		foreach (string item in (from s in indexClusterState
			where s.Value.IsInvalid
			select s.Key).Where(lookup.Contains))
		{
			clusterReplicationStateBuilder.RemoveInSync(item);
			clusterReplicationStateBuilder.AddLeaveBehind(item);
		}
		bool flag = StoreIfChanged(cluster, clusterReplicationStateBuilder, logAppender);
		if (flag)
		{
			logAppender.Add("Left behind invalid members.", "LeaveBehindInvalid", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\MemberSynchronizationController.cs", 60);
		}
		return flag;
	}

	public void ProcessSynchronizationStatus(Cluster cluster, IndexClusterState indexClusterState, ILogMessageBuilder logAppender)
	{
		MemberSynchronizationData primarySynchronizationState = GetPrimarySynchronizationState(cluster, indexClusterState);
		if (primarySynchronizationState != null)
		{
			ClusterReplicationStateBuilder builder = new ClusterReplicationStateBuilder(cluster.ReplicationStatus, logAppender);
			DoPromotion(indexClusterState, primarySynchronizationState, builder);
			DoLeaveBehind(cluster, indexClusterState, primarySynchronizationState, builder, logAppender);
			StoreIfChanged(cluster, builder, logAppender);
		}
	}

	private void DoLeaveBehind(Cluster cluster, IndexClusterState indexClusterState, MemberSynchronizationData primaryState, ClusterReplicationStateBuilder builder, ILogMessageBuilder logAppender)
	{
		foreach (string item in GetMembersTobeLeftBehind(primaryState, builder, indexClusterState, logAppender))
		{
			builder.RemoveInSync(item);
			builder.AddLeaveBehind(item);
		}
		if (!KillSwitch.IsActivated(leaveBehindExcludedKillswitch, leaveBehindExcludedKillswitchDate, leaveBehindExcludedKillSwitchLabel))
		{
			foreach (string item2 in cluster.GetMembersNotPreferredAsPrimary().Except(cluster.Members.Keys))
			{
				logAppender.Format("DoLeaveBehind", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\MemberSynchronizationController.cs", 101).Add("Leaving behind {0} as it left the cluster and it is still marked as excluded for {1:f} more seconds", new object[2]
				{
					item2,
					cluster.MemberIsNotPreferredAsPrimaryUntil(item2).TotalSeconds
				});
				builder.RemoveInSync(item2);
				builder.AddLeaveBehind(item2);
			}
		}
		if (!Flighting.IsFeatureEnabled("TWSShortLeaveBehindTimeout"))
		{
			return;
		}
		foreach (string item3 in ((IEnumerable<string>)primaryState.PendingLastGeneration).Except(cluster.Members.Keys.Except(builder.LeaveBehind)))
		{
			logAppender.Format("DoLeaveBehind", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\MemberSynchronizationController.cs", 113).Add("Leaving behind {0} as it left the cluster", new object[1] { item3 });
			builder.RemoveInSync(item3);
			builder.AddLeaveBehind(item3);
		}
	}

	private void DoPromotion(IndexClusterState indexClusterState, MemberSynchronizationData primaryState, ClusterReplicationStateBuilder builder)
	{
		foreach (string item in GetMembersToBePromoted(indexClusterState, primaryState))
		{
			builder.AddInSync(item);
			builder.RemoveLeaveBehind(item);
		}
	}

	private IEnumerable<string> GetMembersTobeLeftBehind(MemberSynchronizationData primaryState, ClusterReplicationStateBuilder builder, IndexClusterState indexClusterState, ILogMessageBuilder logAppender)
	{
		if (ShouldLeaveBehind(primaryState, builder, indexClusterState, logAppender))
		{
			ILookup<string, string> lookup = builder.Build().AllMembers().ToLookup((string m) => m);
			return ((IEnumerable<string>)primaryState.PendingLastGeneration).Where(lookup.Contains);
		}
		return Enumerable.Empty<string>();
	}

	private bool StoreIfChanged(Cluster cluster, ClusterReplicationStateBuilder builder, ILogMessageBuilder logAppender)
	{
		if (builder.Altered)
		{
			ClusterReplicationStatus val = builder.Build();
			logAppender.Format("StoreIfChanged", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\MemberSynchronizationController.cs", 152).Add("Trying to store new replication status, previous: [{0}] new: [{1}]", new object[2]
			{
				cluster.ReplicationStatus.CompactToString(),
				val.CompactToString()
			});
			replicationStatusStore.TrySetStatus(cluster.IndexSystemName, cluster.ClusterName, val);
		}
		return builder.Altered;
	}

	private bool ShouldLeaveBehind(MemberSynchronizationData primaryState, ClusterReplicationStateBuilder builder, IndexClusterState indexClusterState, ILogMessageBuilder logAppender)
	{
		if (!((IEnumerable<string>)primaryState.PendingLastGeneration).Any())
		{
			return false;
		}
		if (primaryState.PendingWaitedTime > primaryState.PrepareGenerationTimeout)
		{
			logAppender.Format("ShouldLeaveBehind", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\MemberSynchronizationController.cs", 179).Add("Primary has been waiting for [{0}] for {1:f} seconds, should trigger leave behind.", new object[2]
			{
				string.Join(", ", (IEnumerable<string>)primaryState.PendingLastGeneration),
				primaryState.PendingWaitedTime.TotalSeconds
			});
			return true;
		}
		if (primaryState.PendingWaitedTime > primaryState.OptimisticLeaveBehindTimeout)
		{
			SortedSet<string> sortedSet = new SortedSet<string>(builder.InSync.Except((IEnumerable<string>)primaryState.PendingLastGeneration));
			bool flag = IsFaultTolerant(indexClusterState, sortedSet);
			if (flag)
			{
				logAppender.Format("ShouldLeaveBehind", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\MemberSynchronizationController.cs", 193).Add("Primary has been waiting for [{0}] for {1:f} seconds, should leave behind since remaining sync set [{2}] is fault tolerant.", new object[3]
				{
					string.Join(", ", (IEnumerable<string>)primaryState.PendingLastGeneration),
					primaryState.PendingWaitedTime.TotalSeconds,
					string.Join(", ", sortedSet)
				});
			}
			return flag;
		}
		return false;
	}

	private IEnumerable<string> GetMembersToBePromoted(IndexClusterState clusterState, MemberSynchronizationData primaryState)
	{
		ILookup<string, string> memberLookup = clusterState.ReplicationState.AllMembers().ToLookup((string m) => m);
		return from k in clusterState
			where primaryState.LeftBehindMembersCaughtUp.Contains(k.Key)
			where memberLookup.Contains(k.Key)
			where MemberIsGood(k.Value)
			select k.Key;
	}

	private bool IsFaultTolerant(IndexClusterState clusterState, ISet<string> remainingMembers)
	{
		return clusterState.Where((KeyValuePair<string, ClusterMemberState> m) => remainingMembers.Contains(m.Key)).Count((KeyValuePair<string, ClusterMemberState> s) => MemberIsGood(s.Value)) > 1;
	}

	private bool MemberIsGood(ClusterMemberState state)
	{
		if (!state.WorstIssueReported.MoreCriticalThan((Severity)255) && !state.IsInvalid)
		{
			return !state.IsSeeding;
		}
		return false;
	}
}
