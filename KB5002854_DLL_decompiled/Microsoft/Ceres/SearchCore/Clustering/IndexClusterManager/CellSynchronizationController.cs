using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.Util;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.IndexController;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class CellSynchronizationController
{
	private readonly IClusterReplicationStatusStorage replicationStatusStore;

	public CellSynchronizationController(IClusterReplicationStatusStorage replicationStatusStore)
	{
		this.replicationStatusStore = replicationStatusStore;
	}

	public void ProcessSynchronizationStatus(Cluster cluster, IndexClusterState state, ILogMessageBuilder stateLogger)
	{
		ClusterReplicationStateBuilder clusterReplicationStateBuilder = new ClusterReplicationStateBuilder(cluster.ReplicationStatus, stateLogger);
		ClusterMemberState orDefault = state.GetOrDefault(cluster.Primary);
		if (cluster.Primary != null && orDefault != null)
		{
			PromoteValidCellsInSyncWithPrimary(orDefault, clusterReplicationStateBuilder, state, stateLogger);
			LeaveBehindSlowCells(orDefault, clusterReplicationStateBuilder);
			PromoteCellsReportedInSyncByPrimary(orDefault, clusterReplicationStateBuilder, state);
			if (clusterReplicationStateBuilder.Altered)
			{
				stateLogger.Format("ProcessSynchronizationStatus", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\CellSynchronizationController.cs", 36).Add("Did changes to replication state based on info from primary, slow: [{0}], new sync: [{1}]", new object[2]
				{
					string.Join(", ", orDefault.State.SlowIndexCells ?? new HashSet<string>()),
					string.Join(", ", orDefault.State.NewInSyncCells ?? new HashSet<string>())
				});
				WriteSynchronizationStatusToCluster(cluster, clusterReplicationStateBuilder, stateLogger);
			}
		}
	}

	private void WriteSynchronizationStatusToCluster(Cluster cluster, ClusterReplicationStateBuilder repState, ILogMessageBuilder stateLogger)
	{
		if (!replicationStatusStore.TrySetStatus(cluster.IndexSystemName, cluster.ClusterName, repState.Build()))
		{
			stateLogger.Format("WriteSynchronizationStatusToCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\CellSynchronizationController.cs", 50).Add("Failed to Write updated replication state to cluster manager.", new object[0]);
		}
		else
		{
			stateLogger.Format("WriteSynchronizationStatusToCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\CellSynchronizationController.cs", 54).Add("Wrote updated replication state to cluster manager.", new object[0]);
		}
	}

	private static void PromoteValidCellsInSyncWithPrimary(ClusterMemberState primaryState, ClusterReplicationStateBuilder repState, IndexClusterState state, ILogMessageBuilder stateLogger)
	{
		foreach (string item in from s in state
			where !repState.InSync.Contains(s.Key) && !s.Value.IsInvalid && s.Value.LastGenerationCompleted >= primaryState.LastGenerationCompleted
			select s.Key)
		{
			stateLogger.Format("PromoteValidCellsInSyncWithPrimary", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\CellSynchronizationController.cs", 65).Add("Adding member {0} to sync set as it has committed the same generation as the primary {1}", new object[2] { item, primaryState.LastGenerationCompleted });
			repState.AddInSync(item);
		}
	}

	private static void LeaveBehindSlowCells(ClusterMemberState primary, ClusterReplicationStateBuilder repState)
	{
		foreach (string item in primary.State.SlowIndexCells ?? new HashSet<string>())
		{
			repState.AddLeaveBehind(item);
			repState.RemoveInSync(item);
		}
	}

	private static void PromoteCellsReportedInSyncByPrimary(ClusterMemberState primary, ClusterReplicationStateBuilder repState, IndexClusterState state)
	{
		foreach (string item in primary.State.NewInSyncCells ?? new HashSet<string>())
		{
			if (state.TryGetValue(item, out var value) && value.State != null)
			{
				repState.AddInSync(item);
				repState.RemoveLeaveBehind(item);
			}
		}
	}
}
