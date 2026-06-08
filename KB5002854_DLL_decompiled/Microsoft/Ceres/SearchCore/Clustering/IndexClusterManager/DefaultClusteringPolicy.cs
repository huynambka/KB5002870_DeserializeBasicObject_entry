using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.Common.Utils.LogFront.Uls;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin.Clustering;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.Logic;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.IndexController;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class DefaultClusteringPolicy : IClusteringPolicy
{
	private static readonly LogContext log = new LogContext(typeof(IClusteringPolicy));

	private readonly IClusterReplicationStatusStorage replicationStatusStore;

	private readonly IIndexClusterInternalManagerService service;

	private readonly IIndexSystemChangeLockSet indexSystemChangeLockSet;

	private readonly CollectionLogger lastClusterStateLogger;

	private readonly SeedController seedController;

	private readonly PrimaryController primaryController;

	private readonly CellSynchronizationController syncronizationController;

	private readonly MemberSynchronizationController memberSyncronizationController;

	private readonly FaultToleranceEventController faultToleranceEventController;

	private readonly ClusterStateController clusterStateController;

	private readonly InvalidationController invalidationController;

	public DefaultClusteringPolicy(IDefaultClusteringPolicyConfig config, IClusterReplicationStatusStorage replicationStatusStore, IIndexClusterInternalManagerService service, IIndexSystemChangeLockSet indexSystemChangeLockSet)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		this.replicationStatusStore = replicationStatusStore;
		this.service = service;
		this.indexSystemChangeLockSet = indexSystemChangeLockSet;
		lastClusterStateLogger = CollectionLogger.Create((ILogFactory)new UlsLogFactory((IClock)null), (LogCategory)0, (string)null).LogOnEdges().UseLogLevel((LogLevel)2)
			.TraceTag(5769225u, ".ctor", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\DefaultClusteringPolicy.cs", 47);
		seedController = new SeedController();
		primaryController = new PrimaryController((IIndexClusterManagerService)service, replicationStatusStore);
		syncronizationController = new CellSynchronizationController(replicationStatusStore);
		memberSyncronizationController = new MemberSynchronizationController(replicationStatusStore);
		faultToleranceEventController = new FaultToleranceEventController(new UlsClusterManagerTraceEvents(), config, (IClock)new SystemClock(), indexSystemChangeLockSet)
		{
			GracePeriod = TimeSpan.FromMinutes(90.0)
		};
		clusterStateController = new ClusterStateController(service);
		invalidationController = new InvalidationController(config);
	}

	public void PollClustersAndPushUpdates()
	{
		try
		{
			UpdateClusters();
		}
		finally
		{
			replicationStatusStore.MaybeFlushStatusChanges();
		}
	}

	private void UpdateClusters()
	{
		lastClusterStateLogger.InitializeIteration();
		IList<Cluster> clusters = ((IIndexClusterManagerService)service).Clusters;
		ClusterStateMap clusterStates = new ClusterStateMap();
		foreach (Cluster item in clusters)
		{
			Cluster clusterCopy = item;
			ILogMessageBuilder stateLogger = lastClusterStateLogger.BuildLog(item.GetId().ToString());
			try
			{
				indexSystemChangeLockSet.AquireLockAndRun(item.IndexSystemName, delegate
				{
					UpdateCluster(clusterCopy, clusterStates, stateLogger);
				}, delegate
				{
					stateLogger.Format("UpdateClusters", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\DefaultClusteringPolicy.cs", 90).Add("Clustering locked for index system. Skipping", new object[0]);
				});
			}
			finally
			{
				if (stateLogger != null)
				{
					((IDisposable)stateLogger).Dispose();
				}
			}
		}
		lastClusterStateLogger.FinalizeIteration();
		faultToleranceEventController.ProcessFaultToleranceStatus(clusters, clusterStates);
	}

	internal void UpdateCluster(Cluster cluster, ClusterStateMap clusterStates, ILogMessageBuilder stateLogger)
	{
		if (replicationStatusStore.IsClusterUpdatePending(cluster.IndexSystemName, cluster.ClusterName))
		{
			ProcessClusterWithPendingUpdates(cluster, clusterStates, stateLogger);
		}
		else
		{
			ProcessCluster(cluster, clusterStates, stateLogger);
		}
		Cluster val = ((IIndexClusterManagerService)service).Cluster(cluster.ClusterName);
		if (val != null)
		{
			MaybeUpdateClusterReplicationStatus(val, stateLogger);
			clusterStateController.ProcessCluster(val);
		}
	}

	private void ProcessCluster(Cluster cluster, ClusterStateMap clusterStates, ILogMessageBuilder stateLogger)
	{
		MaybeUpdateClusterReplicationStatus(cluster, stateLogger);
		IndexClusterState indexClusterState = BuildClusterState(clusterStates, cluster);
		if (indexClusterState.Count == 0)
		{
			stateLogger.Add("No members found.", "ProcessCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\DefaultClusteringPolicy.cs", 132);
			return;
		}
		if (cluster.ReplicationStatus == null || !cluster.ReplicationStatus.CompletelyDescribes(indexClusterState) || cluster.ReplicationStatus.AllMembers().Count() > indexClusterState.HeardOfMemberCount)
		{
			AdjustClusterState(cluster, indexClusterState, stateLogger);
			return;
		}
		indexClusterState.ReplicationState = cluster.ReplicationStatus;
		invalidationController.InvalidateBadMemberIfOtherSeedingSourceExist(cluster, indexClusterState, stateLogger);
		if (primaryController.ProcessPrimaryStatus(cluster, indexClusterState, stateLogger) && !memberSyncronizationController.LeaveBehindInvalid(cluster, indexClusterState, stateLogger))
		{
			seedController.ProcessSeedStatus(cluster, indexClusterState, stateLogger);
			if (memberSyncronizationController.GetPrimarySynchronizationState(cluster, indexClusterState) != null)
			{
				memberSyncronizationController.ProcessSynchronizationStatus(cluster, indexClusterState, stateLogger);
			}
			else
			{
				syncronizationController.ProcessSynchronizationStatus(cluster, indexClusterState, stateLogger);
			}
		}
	}

	private void ProcessClusterWithPendingUpdates(Cluster cluster, ClusterStateMap clusterStates, ILogMessageBuilder stateLogger)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		stateLogger.Add("Replication status updates were pending.", "ProcessClusterWithPendingUpdates", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\DefaultClusteringPolicy.cs", 184);
		if (cluster.Primary != null)
		{
			stateLogger.Format("ProcessClusterWithPendingUpdates", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\DefaultClusteringPolicy.cs", 187).Add("Primary is set to {0}.", new object[1] { cluster.Primary });
			IndexClusterState indexClusterState = BuildClusterState(clusterStates, cluster);
			ClusterReplicationStatus val = cluster.ReplicationStatus;
			if (val == null && indexClusterState.HasStateFromAllMembers)
			{
				val = new ClusterReplicationStatus((IList<string>)indexClusterState.Keys.ToList(), (IList<string>)new string[0]);
			}
			string text = null;
			if (val != null)
			{
				indexClusterState.SetPossiblyIncompleteReplicationState(val);
				text = indexClusterState.SingleAgreedPreferredPrimary(stateLogger);
			}
			if (text != cluster.Primary)
			{
				stateLogger.Format("ProcessClusterWithPendingUpdates", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\DefaultClusteringPolicy.cs", 207).Add("New primary is {0}.", new object[1] { text ?? "(null)" });
				((IIndexClusterManagerService)service).SetClusterPrimary(cluster.ClusterName, text);
			}
		}
	}

	public void SetSeedingTimeOuts(TimeSpan waitForSeedingStarted, TimeSpan waitForSeedingEnded)
	{
		seedController.WaitForSeedingStarted = waitForSeedingStarted;
		seedController.WaitForSeedingEnded = waitForSeedingEnded;
	}

	private void AdjustClusterState(Cluster cluster, IndexClusterState clusterState, ILogMessageBuilder stateLogger)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ClusterReplicationStatus replicationState = (ClusterReplicationStatus)(((object)cluster.ReplicationStatus) ?? ((object)new ClusterReplicationStatus((IList<string>)new string[0], (IList<string>)new string[0])));
		replicationState = replicationState.AddMissing(clusterState, stateLogger);
		if (cluster.Members.Count >= clusterState.HeardOfMemberCount && replicationState.ContainsAll(cluster.Members.Keys))
		{
			replicationState = replicationState.RemoveUnknown(cluster.Members.Keys, stateLogger);
		}
		else if (replicationState.AllMembers().Except(cluster.Members.Keys).Any())
		{
			stateLogger.Add("Unknown members in cluster replication state, but have not got info from all members, so not removing them.", "AdjustClusterState", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\DefaultClusteringPolicy.cs", 230);
		}
		if (!replicationState.ConceptuallyEqual(cluster.ReplicationStatus))
		{
			replicationStatusStore.TrySetStatus(cluster.IndexSystemName, cluster.ClusterName, replicationState);
		}
	}

	private void MaybeUpdateClusterReplicationStatus(Cluster cluster, ILogMessageBuilder stateLogger)
	{
		ClusterReplicationStatus status = replicationStatusStore.GetStatus(cluster.IndexSystemName, cluster.ClusterName);
		if (status != null && (cluster.ReplicationStatus == null || !cluster.ReplicationStatus.Equals(status)))
		{
			stateLogger.Format("MaybeUpdateClusterReplicationStatus", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\DefaultClusteringPolicy.cs", 249).Add("Pushing replication state {0} to members.", new object[1] { status.CompactToString() });
			((IIndexClusterManagerService)service).SetClusterReplication(cluster, status);
			cluster.ReplicationStatus = status;
		}
	}

	private IndexClusterState GetMemberStates(Cluster cluster, string primary)
	{
		//IL_00f4: Expected O, but got Unknown
		IndexClusterState indexClusterState = new IndexClusterState();
		foreach (KeyValuePair<string, IClusterMember> item in cluster.Members.Where((KeyValuePair<string, IClusterMember> m) => m.Key != primary).Concat(cluster.Members.Where((KeyValuePair<string, IClusterMember> m) => m.Key == primary)))
		{
			string key = item.Key;
			IClusterMember value = item.Value;
			if (!cluster.MemberInfos.ContainsKey(key))
			{
				service.TryUpdateMemberInfo(cluster.ClusterName, key);
			}
			try
			{
				IndexingState val = service.PollIndexingState(cluster, value);
				if (val != null)
				{
					indexClusterState.Add(key, new ClusterMemberState(val));
				}
			}
			catch (StaleServiceReferenceException)
			{
				if (log.IsVerboseExEnabled())
				{
					ULS.SendTraceTag(4248388u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)200, log.Format("Stale service when getting indexing state from {0}", new object[1] { key }));
				}
			}
			catch (ServiceInvocationException ex2)
			{
				ServiceInvocationException ex3 = ex2;
				ULS.SendTraceTag(4248389u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE("Exception when getting indexing state from " + key, (Exception)(object)ex3));
			}
		}
		if (primary == null)
		{
			string text = indexClusterState.SingleAgreedPrimary();
			if (text != null)
			{
				return GetMemberStates(cluster, text);
			}
		}
		return indexClusterState;
	}

	private IndexClusterState BuildClusterState(ClusterStateMap map, Cluster cluster)
	{
		return map.Add(cluster.GetId(), GetMemberStates(cluster, cluster.Primary));
	}
}
