using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.Logic;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.IndexController;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class PrimaryController
{
	private readonly IIndexClusterManagerService service;

	private readonly IClusterReplicationStatusStorage replicationStatusStorage;

	private readonly string withdrawPermitOnReElectionKillSwitchLabel = "Withdraw leave behind permits";

	private readonly string withdrawPermitOnReElectionKillswitchDate = "2018-02-05";

	private readonly Guid withdrawPermitOnReElectionKillswitch = new Guid("3D2838C1-AB60-43D2-9D32-79E5055B09C1");

	public PrimaryController(IIndexClusterManagerService service, IClusterReplicationStatusStorage replicationStatusStorage)
	{
		this.service = service;
		this.replicationStatusStorage = replicationStatusStorage;
	}

	public bool ProcessPrimaryStatus(Cluster cluster, IndexClusterState state, ILogMessageBuilder log)
	{
		VerifyEqualAndCompleteReplicationStates(cluster, state);
		if (cluster.Primary != null)
		{
			string preferredPrimary = state.SingleAgreedPreferredPrimary(log);
			if (preferredPrimary == cluster.Primary)
			{
				if (cluster.IsPreferredAsPrimary(preferredPrimary))
				{
					log.Format("ProcessPrimaryStatus", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\PrimaryController.cs", 81).Add("All {0} members agree on preferred primary {1}.", new object[2] { state.Count, cluster.Primary });
					return true;
				}
				if (state.TryGetValue(preferredPrimary, out var preferredPrimaryState))
				{
					IEnumerable<KeyValuePair<string, ClusterMemberState>> source = state.Where((KeyValuePair<string, ClusterMemberState> t) => t.Key != preferredPrimary && t.Value.IsPrimaryCandidate() && t.Value.State.LastGenerationCompleted >= preferredPrimaryState.LastGenerationCompleted && state.ReplicationState.RequiredSynchronizationMembers.Contains(t.Key));
					if (!source.Any() || !(preferredPrimary != state.PreferredPrimary(cluster.NotPreferredAsPrimary)))
					{
						log.Format("ProcessPrimaryStatus", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\PrimaryController.cs", 68).Add("All {0} members agree on preferred primary {1}. It is excluded by the cluster manager for {2:0} more seconds but there is no other alternatives so using this.", new object[3]
						{
							state.Count,
							cluster.Primary,
							cluster.MemberIsNotPreferredAsPrimaryUntil(preferredPrimary).TotalSeconds
						});
						return true;
					}
					log.Format("ProcessPrimaryStatus", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\PrimaryController.cs", 58).Add("All {0} members agree on preferred primary {1} but it is excluded by the cluster manager for {2:0} more seconds so re-electing another.", new object[3]
					{
						state.Count,
						cluster.Primary,
						cluster.MemberIsNotPreferredAsPrimaryUntil(preferredPrimary).TotalSeconds
					});
				}
			}
			if (state.HasMultiplePrimaries())
			{
				ForceClusterUpdate(cluster, state, log);
				return false;
			}
		}
		string text = SelectPrimary(cluster, state, log);
		if (text == null && cluster.Primary != null)
		{
			SetClusterPrimary(cluster, null, log);
			if (!KillSwitch.IsActivated(withdrawPermitOnReElectionKillswitch, withdrawPermitOnReElectionKillswitchDate, withdrawPermitOnReElectionKillSwitchLabel))
			{
				WithdrawPermitsForLeaveBehind(cluster, state, log);
			}
		}
		else if (text != null && state.ReplicationState.AllowsPrimary(text))
		{
			SetClusterPrimary(cluster, text, log);
		}
		else if (text != null)
		{
			PrepareReplicationStatusForPrimarySelection(cluster, text, state, log);
		}
		else
		{
			log.Add("Failed to find a primary candidate to elect.", "ProcessPrimaryStatus", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\PrimaryController.cs", 122);
		}
		return false;
	}

	private void ForceClusterUpdate(Cluster cluster, IndexClusterState state, ILogMessageBuilder log)
	{
		log.Format("ForceClusterUpdate", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\PrimaryController.cs", 130).Add("Multiple primaries. Forcing cluster update. Registered primary is {0}.", new object[1] { cluster.Primary });
		service.ForceClusterUpdate(cluster.ClusterName);
	}

	private static string SelectPrimary(Cluster cluster, IndexClusterState state, ILogMessageBuilder log)
	{
		string text = state.PreferredPrimary(cluster.NotPreferredAsPrimary);
		log.Format("SelectPrimary", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\PrimaryController.cs", 139).Add("Old primary was {0}. Elected preferred primary {1} after having states of {2}/{3} nodes. Did{4} have state from all members. Replication state({5}). Member states: {6}", new object[7]
		{
			cluster.Primary ?? "(null)",
			text ?? "(null)",
			state.Count,
			state.HeardOfMemberCount,
			state.HasStateFromAllMembers ? string.Empty : " not",
			state.ReplicationState.CompactToString(),
			Environment.NewLine + string.Join(Environment.NewLine, state.Select((KeyValuePair<string, ClusterMemberState> m) => m.Key + " => " + m.Value.State))
		});
		return text;
	}

	private void SetClusterPrimary(Cluster cluster, string primary, ILogMessageBuilder log)
	{
		log.Format("SetClusterPrimary", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\PrimaryController.cs", 154).Add("Published {0} as primary.", new object[1] { primary ?? "(null)" });
		service.SetClusterPrimary(cluster.ClusterName, primary);
		cluster.Primary = primary;
	}

	private void PrepareReplicationStatusForPrimarySelection(Cluster cluster, string newPrimary, IndexClusterState indexingStates, ILogMessageBuilder log)
	{
		ClusterReplicationStatus replicationState = indexingStates.ReplicationState.PromoteAndLeaveBehindRest(newPrimary);
		long lastGenerationCompleted = indexingStates[newPrimary].State.LastGenerationCompleted;
		replicationState = replicationState.LeaveBehindMembersWithGenerationLessThan(indexingStates, (lastGenerationCompleted > 0) ? (lastGenerationCompleted - 1) : lastGenerationCompleted);
		log.Format("PrepareReplicationStatusForPrimarySelection", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\PrimaryController.cs", 168).Add("Prepared new replication state to select {0} as primary: {1}", new object[2]
		{
			newPrimary,
			replicationState.CompactToString()
		});
		replicationStatusStorage.TrySetStatus(cluster.IndexSystemName, cluster.ClusterName, replicationState);
	}

	private void WithdrawPermitsForLeaveBehind(Cluster cluster, IndexClusterState indexingStates, ILogMessageBuilder log)
	{
		IEnumerable<string> enumerable = indexingStates.ReplicationState.PermittedLeaveBehindMembers.Where((string t) => indexingStates.ReplicationState.RequiredSynchronizationMembers.Contains(t) && indexingStates[t].IsPrimaryCandidate());
		if (enumerable.Any())
		{
			ClusterReplicationStatus val = indexingStates.ReplicationState.WithdrawPermitsForLeaveBehind(enumerable);
			log.Format("WithdrawPermitsForLeaveBehind", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\PrimaryController.cs", 180).Add("Withdraw permits for leaving behind in replication state for select a new primary: {0}", new object[1] { val.CompactToString() });
			replicationStatusStorage.TrySetStatus(cluster.IndexSystemName, cluster.ClusterName, val);
		}
	}

	private static void VerifyEqualAndCompleteReplicationStates(Cluster cluster, IndexClusterState state)
	{
		Verify.NotNull<Cluster>(cluster, "cluster");
		Verify.NotNull<IndexClusterState>(state, "state");
		Verify.NotNull<ClusterReplicationStatus>(cluster.ReplicationStatus, "cluster.ReplicationStatus");
		Verify.NotNull<ClusterReplicationStatus>(state.ReplicationState, "state.ReplicationState");
		if (!cluster.ReplicationStatus.Equals(state.ReplicationState))
		{
			throw new ArgumentException("Replication state in cluster and state should match up.");
		}
	}
}
