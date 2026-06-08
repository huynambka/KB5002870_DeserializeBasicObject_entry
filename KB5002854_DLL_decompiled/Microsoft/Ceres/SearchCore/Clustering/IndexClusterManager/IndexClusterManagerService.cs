using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.Common.Utils.LogFront.Uls;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.HealthCheck;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Clustering;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.IndexController;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class IndexClusterManagerService : IIndexClusterInternalManagerService, IIndexClusterManagerService, IComponentHealthService
{
	private sealed class IndexClusterManagerMutex
	{
	}

	private static readonly ILogFront log = new UlsLogFactory((IClock)null).CreateLogger((LogCategory)0, string.Empty);

	private readonly IndexClusterManagerMutex mutex = new IndexClusterManagerMutex();

	private readonly Dictionary<string, Cluster> clusters = new Dictionary<string, Cluster>();

	private readonly IClusterStateWorkerManager clusterStateWorkerManager;

	private readonly IClusterReplicationStatusStorage replicationStatusStorage;

	private readonly Dictionary<string, bool> allRunningBackupJobsShouldEnd;

	private static readonly TimeSpan fallbackOptimisticTimeout = TimeSpan.FromSeconds(10.0);

	private static readonly TimeSpan fallbackRegularTimeout = TimeSpan.FromMinutes(15.0);

	private readonly IDictionary<Cluster, MemberSynchronizationData> recoveryLeaveBehindData = new Dictionary<Cluster, MemberSynchronizationData>();

	private readonly IDefaultClusteringPolicyConfig clusteringPolicyConfig;

	private IndexSystemChangeLockSet indexSystemChangeLockSet;

	private volatile bool isActive;

	public TimeSpan ClusterCheckSleepTime { get; set; }

	public int MaxClusterCheckIterationsForRestore { get; set; }

	internal IThreadManager ThreadManager
	{
		get
		{
			return clusterStateWorkerManager.ThreadManager;
		}
		set
		{
			clusterStateWorkerManager.ThreadManager = value;
		}
	}

	public IList<Cluster> Clusters
	{
		get
		{
			lock (mutex)
			{
				return new List<Cluster>(clusters.Values.Select((Cluster m) => m.Clone()));
			}
		}
	}

	public IndexClusterManagerService(IClusterReplicationStatusStorage replicationStatusStorage, IClusterStateWorkerManager clusterStateWorkerManager, IDefaultClusteringPolicyConfig clusteringPolicyConfig)
	{
		this.replicationStatusStorage = replicationStatusStorage;
		this.clusterStateWorkerManager = clusterStateWorkerManager;
		this.clusteringPolicyConfig = clusteringPolicyConfig;
		allRunningBackupJobsShouldEnd = new Dictionary<string, bool>();
		ClusterCheckSleepTime = TimeSpan.FromSeconds(10.0);
		indexSystemChangeLockSet = new IndexSystemChangeLockSet(log);
	}

	internal void SetWorkerTimeOuts(TimeSpan newSleepTime, TimeSpan newWaitForSeedingStarted, TimeSpan newWaitForSeedingEnded)
	{
		clusterStateWorkerManager.SetWorkerTimeOuts(newSleepTime, newWaitForSeedingStarted, newWaitForSeedingEnded);
	}

	internal bool ClusterIsSynced(string cluster)
	{
		return false;
	}

	internal bool ClusterIsReadyForFeed(string cluster)
	{
		lock (mutex)
		{
			if (!clusters.TryGetValue(cluster, out var value))
			{
				return false;
			}
			if (value.ReplicationStatus == null)
			{
				((ILevelMessageLogger)log.TraceTag(2397970u, "ClusterIsReadyForFeed", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 115)).High("Cluster has not decided on a replication status.", new object[0]);
				return false;
			}
			foreach (string requiredSynchronizationMember in value.ReplicationStatus.RequiredSynchronizationMembers)
			{
				if (!value.Members.ContainsKey(requiredSynchronizationMember))
				{
					((ILevelMessageLogger)log.TraceTag(2397971u, "ClusterIsReadyForFeed", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 125)).High("Cluster {0} is missing member {1} for feeding.", new object[2] { cluster, requiredSynchronizationMember });
					return false;
				}
			}
			return true;
		}
	}

	public void ForceClusterUpdate(string cluster)
	{
		Verify.NotNull<string>(cluster, "cluster");
		lock (mutex)
		{
			if (!clusters.TryGetValue(cluster, out var value))
			{
				((ILevelMessageLogger)log.TraceTag(4532241u, "ForceClusterUpdate", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 142)).High("No members from cluster {0} registered, ignoring ForceClusterUpdate.", new object[1] { cluster });
				return;
			}
			((ILevelMessageLogger)log.TraceTag(2397972u, "ForceClusterUpdate", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 146)).High("Forcing update for cluster {0}.", new object[1] { cluster });
			Cluster obj = value;
			obj.SequenceId += 1;
		}
	}

	public void SetClusterPrimary(string cluster, string memberName)
	{
		Verify.NotNull<string>(cluster, "cluster");
		lock (mutex)
		{
			if (!clusters.TryGetValue(cluster, out var value))
			{
				((ILevelMessageLogger)log.TraceTag(4532242u, "SetClusterPrimary", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 160)).High("No members from cluster {0} registered, ignoring SetClusterPrimary.", new object[1] { cluster });
				return;
			}
			((ILevelMessageLogger)log.TraceTag(2397973u, "SetClusterPrimary", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 164)).High("Setting member {0} as primary in cluster {1}.", new object[2] { memberName, cluster });
			value.Primary = memberName;
			Cluster obj = value;
			obj.SequenceId += 1;
		}
	}

	public void SetClusterMembersNotPreferredAsPrimary(IEnumerable<string> hostNames, TimeSpan period)
	{
		bool flag = false;
		lock (mutex)
		{
			List<string> list = hostNames.ToList();
			foreach (Cluster value2 in clusters.Values)
			{
				foreach (IndexClusterMemberInfo member in GetMembers(value2.ClusterName))
				{
					string item = member.Host.Split('.')[0].ToUpper();
					if (!list.Contains(item))
					{
						continue;
					}
					((ILevelMessageLogger)log.TraceTag(36559006u, "SetClusterMembersNotPreferredAsPrimary", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 188)).High("Setting member {0} to not be preferred as primary in cluster {1} for a period of {2} seconds.", new object[3] { member.Name, value2.ClusterName, period.TotalSeconds });
					if (clusters.TryGetValue(value2.ClusterName, out var value))
					{
						value.SetMemberNotPreferredAsPrimary(member.Name, period);
						if (member.Name == value.Primary)
						{
							Cluster obj = value;
							obj.SequenceId += 1;
							flag = true;
						}
					}
				}
			}
		}
		if (flag)
		{
			clusterStateWorkerManager.Wake();
		}
	}

	public void SetClusterMembersNotPreferredAsPrimary(Dictionary<string, List<string>> indexSystemsCells, TimeSpan period)
	{
		bool flag = false;
		lock (mutex)
		{
			foreach (KeyValuePair<string, List<string>> indexSystemsCell in indexSystemsCells)
			{
				foreach (Cluster item in GetClustersForIndexSystem(indexSystemsCell.Key))
				{
					foreach (IndexClusterMemberInfo member in GetMembers(item.ClusterName))
					{
						if (!indexSystemsCell.Value.Contains(member.Name))
						{
							continue;
						}
						((ILevelMessageLogger)log.TraceTag(36559008u, "SetClusterMembersNotPreferredAsPrimary", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 231)).High("Setting member {0} to not be preferred as primary in cluster {1} for a period of {2} seconds.", new object[3] { member.Name, item.ClusterName, period.TotalSeconds });
						if (clusters.TryGetValue(item.ClusterName, out var value))
						{
							value.SetMemberNotPreferredAsPrimary(member.Name, period);
							if (member.Name == value.Primary)
							{
								Cluster obj = value;
								obj.SequenceId += 1;
								flag = true;
							}
						}
					}
				}
			}
		}
		if (flag)
		{
			clusterStateWorkerManager.Wake();
		}
	}

	public void SetClusterReplication(Cluster cluster, ClusterReplicationStatus replicationStatus)
	{
		Verify.NotNull<Cluster>(cluster, "cluster");
		Verify.NotNull<ClusterReplicationStatus>(replicationStatus, "replicationStatus");
		lock (mutex)
		{
			if (!clusters.TryGetValue(cluster.ClusterName, out var value))
			{
				((ILevelMessageLogger)log.TraceTag(4532243u, "SetClusterReplication", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 270)).High("No members from cluster {0} registered, ignoring SetClusterReplication.", new object[1] { cluster.ClusterName });
				return;
			}
			if (recoveryLeaveBehindData.Remove(cluster))
			{
				((ILevelMessageLogger)log.TraceTag(7611158u, "SetClusterReplication", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 277)).Medium("Removed recovery leave behind suggestions for cluster: {0}", new object[1] { cluster.ClusterName });
			}
			((ILevelMessageLogger)log.TraceTag(2397975u, "SetClusterReplication", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 281)).High("Updating replication status for cluster {0} to: {1}.", new object[2] { cluster.ClusterName, replicationStatus });
			value.ReplicationStatus = replicationStatus;
			Cluster obj = value;
			obj.SequenceId += 1;
			cluster.SequenceId += 1;
		}
	}

	public ClusterReplicationStatus GetReplicationStatus(Cluster cluster)
	{
		lock (mutex)
		{
			return replicationStatusStorage.GetStatus(cluster.IndexSystemName, cluster.ClusterName);
		}
	}

	public Cluster Cluster(string clusterName)
	{
		lock (mutex)
		{
			if (clusters.TryGetValue(clusterName, out var value))
			{
				return value.Clone();
			}
		}
		return null;
	}

	public List<Cluster> GetClustersForIndexSystem(string indexSystemName)
	{
		lock (mutex)
		{
			return (from x in clusters.Values
				where x.IndexSystemName != null && x.IndexSystemName.Equals(indexSystemName)
				select x.Clone()).ToList();
		}
	}

	internal IList<Cluster> CheckClusters(string indexSystemName, int numFragments, ILogMessageBuilder logBuilder, bool checkSyncSet, bool requireAllMembersOnline = false)
	{
		List<Cluster> clustersForIndexSystem = GetClustersForIndexSystem(indexSystemName);
		logBuilder.Format("CheckClusters", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 350).Add("Checking {0} expected to have {1} partitions{2}{3}: {4}", new object[5]
		{
			indexSystemName,
			numFragments,
			checkSyncSet ? ", requiring one in sync member" : string.Empty,
			requireAllMembersOnline ? ", requiring all members present" : string.Empty,
			string.Join(", ", clustersForIndexSystem)
		});
		if (clustersForIndexSystem.Count != numFragments)
		{
			logBuilder.Format("CheckClusters", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 358).Add("{0}: Expected {1} partitions but found {2}.", new object[3] { indexSystemName, numFragments, clustersForIndexSystem.Count });
			return null;
		}
		if (clustersForIndexSystem.Any((Cluster cluster) => cluster.Members.Count < 1))
		{
			logBuilder.Format("CheckClusters", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 365).Add("{0}: Partition {1} has no members.", new object[2]
			{
				indexSystemName,
				clustersForIndexSystem.First((Cluster c) => c.Members.Count < 1).ClusterName
			});
			return null;
		}
		if (checkSyncSet && (clustersForIndexSystem.Any((Cluster cluster) => cluster.ReplicationStatus == null) || clustersForIndexSystem.Any((Cluster cluster) => cluster.ReplicationStatus.RequiredSynchronizationMembers.Count < 1)))
		{
			logBuilder.Format("CheckClusters", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 374).Add("{0}: Partition {1} has no members in sync.", new object[2]
			{
				indexSystemName,
				clustersForIndexSystem.First((Cluster c) => c.ReplicationStatus == null || c.ReplicationStatus.RequiredSynchronizationMembers.Count < 1).ClusterName
			});
			return null;
		}
		if (requireAllMembersOnline)
		{
			foreach (Cluster item in clustersForIndexSystem)
			{
				int num = EnumerableHelper.MaxOrDefault<int>(from m in item.Members.Values
					where m.IndexingState != null
					select m.IndexingState.MemberCount, int.MaxValue);
				if (item.Members.Count < num)
				{
					logBuilder.Format("CheckClusters", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 388).Add("{0}: We know of {1} of {2} members in cluster {3}.", new object[4]
					{
						indexSystemName,
						item.Members.Count,
						(num == int.MaxValue) ? "unknown" : (string.Empty + num),
						item.ClusterName
					});
					return null;
				}
			}
		}
		logBuilder.Add("Cluster is in acceptable state", "CheckClusters", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 396);
		return clustersForIndexSystem;
	}

	public IList<Cluster> StartBackup(string indexSystemName, int numFragments, Func<bool> checkAborted)
	{
		Verify.NotNull<Func<bool>>(checkAborted);
		while (true)
		{
			ILogMessageBuilder val = ((ILevelMessageLogger)log.TraceTag(8239246u, "StartBackup", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 406)).BuildHigh();
			try
			{
				if (checkAborted())
				{
					val.Add("Aborting", "StartBackup", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 410);
					return null;
				}
				IList<Cluster> list = CheckClusters(indexSystemName, numFragments, val, checkSyncSet: true);
				if (list != null)
				{
					val.Add("Moving ahead with backup", "StartBackup", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 417);
					return list;
				}
				val.Format("StartBackup", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 421).Add("All clusters are not available during backup. Retrying in {0} milliseconds.", new object[1] { ClusterCheckSleepTime.TotalMilliseconds });
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			Thread.Sleep(ClusterCheckSleepTime);
		}
	}

	public IList<Cluster> StartRestore(string indexSystemName, int numFragments, Func<bool> checkAborted)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		((ILevelMessageLogger)log.TraceTag(2397978u, "StartRestore", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 432)).Medium("Starting restore for index system {0} in IndexClusterManagerService", new object[1] { indexSystemName });
		Verify.NotNull<Func<bool>>(checkAborted);
		int num = 0;
		while (true)
		{
			ILogMessageBuilder val = ((ILevelMessageLogger)log.TraceTag(8239249u, "StartRestore", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 438)).BuildHigh();
			try
			{
				if (checkAborted())
				{
					val.Add("Aborting", "StartRestore", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 442);
					return null;
				}
				IList<Cluster> list = CheckClusters(indexSystemName, numFragments, val, checkSyncSet: false, requireAllMembersOnline: true);
				if (list != null)
				{
					Pause(indexSystemName, "Starting restore");
					foreach (Cluster item in list)
					{
						foreach (KeyValuePair<string, IClusterMember> member in item.Members)
						{
							InvalidateMember(member.Key, member.Value, new FailureCode(2397978, "Invalidating for restore", (Severity)0));
						}
					}
					return list;
				}
				if (MaxClusterCheckIterationsForRestore > 0 && ++num >= MaxClusterCheckIterationsForRestore)
				{
					val.Format("StartRestore", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 463).Add("Throwing timeout exception as we have tried {0} times", new object[1] { num });
					throw new TimeoutException("Aborting StartRestore() due to " + num + " failed attempts");
				}
				val.Format("StartRestore", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 467).Add("Cluster not in good state. Sleeping {0} milliseconds before retrying", new object[1] { ClusterCheckSleepTime.TotalMilliseconds });
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			Thread.Sleep(ClusterCheckSleepTime);
		}
	}

	public IList<Cluster> StartRepartitioning(string indexSystemName, int numFragments, int firstNewFragment)
	{
		((ILevelMessageLogger)log.TraceTag(2397980u, "StartRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 476)).High("Starting repartitioning {0} in IndexClusterManagerService", new object[1] { indexSystemName });
		((ILevelMessageLogger)log.TraceTag(2426523u, "StartRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 477)).Medium("Pausing clustering for repartitioning.", new object[0]);
		Pause(indexSystemName, "Starting repartition");
		((ILevelMessageLogger)log.TraceTag(2426524u, "StartRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 479)).Medium("Clustering paused for repartitioning.", new object[0]);
		while (true)
		{
			ILogMessageBuilder val = ((ILevelMessageLogger)log.TraceTag(8239254u, "StartRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 483)).BuildHigh();
			try
			{
				IList<Cluster> list = CheckClusters(indexSystemName, numFragments, val, checkSyncSet: false);
				if (list != null)
				{
					val.Add("Initial cluster check ok. Will recurse to validate further though.", "StartRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 488).Commit();
					list = WaitForClusterToBeReadyForRepartitioning(indexSystemName, numFragments, firstNewFragment, list);
					PropagateClusterStatesToMembers(list);
					return list;
				}
				val.Format("StartRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 494).Add("All clusters are not available during repartitioning. Retrying in {0} milliseconds.", new object[1] { ClusterCheckSleepTime.TotalMilliseconds });
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			WorkerMonitor.Sleep(ClusterCheckSleepTime);
		}
	}

	private IList<Cluster> WaitForClusterToBeReadyForRepartitioning(string indexSystemName, int numFragments, int firstNewFragment, IList<Cluster> indexSystemMembers)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		bool flag = false;
		while (!flag)
		{
			flag = true;
			ILogMessageBuilder val = ((ILevelMessageLogger)log.TraceTag(8239256u, "WaitForClusterToBeReadyForRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 508)).BuildHigh();
			try
			{
				foreach (Cluster item in indexSystemMembers.Where((Cluster c) => c.FragmentIndex >= firstNewFragment))
				{
					Cluster cluster1 = item;
					IEnumerable<string> source = item.Members.Keys.Where((string member) => member != cluster1.Primary);
					ClusterReplicationStatus status = new ClusterReplicationStatus((IList<string>)new string[1] { item.Primary }, (IList<string>)source.ToList());
					if (!SetAndWriteReplicationForCluster(item, status))
					{
						val.Format("WaitForClusterToBeReadyForRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 519).Add("Replication state update not yet finished for cluster {0}", new object[1] { item.ClusterName });
						flag = false;
					}
					foreach (KeyValuePair<string, IClusterMember> member in item.Members)
					{
						InvalidateMember(member.Key, member.Value, new FailureCode(2397980, "Invalidating for repartitioning", (Severity)0));
					}
				}
				indexSystemMembers = CheckClusters(indexSystemName, numFragments, val, checkSyncSet: false);
				for (int num = 0; num < indexSystemMembers.Count; num++)
				{
					Cluster val2 = indexSystemMembers[num];
					if (val2.ReplicationStatus == null || (val2.FragmentIndex >= firstNewFragment && val2.ReplicationStatus.RequiredSynchronizationMembers.Count > 1))
					{
						val.Format("WaitForClusterToBeReadyForRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 537).Add("Cluster {0} not ready yet. Replication state set ? {1}, Fragment index {2} > first new fragment {3}, in sync member count {4}", new object[5]
						{
							val2.ClusterName,
							val2.ReplicationStatus == null,
							val2.FragmentIndex,
							firstNewFragment,
							(val2.ReplicationStatus == null) ? (-1) : val2.ReplicationStatus.RequiredSynchronizationMembers.Count
						});
						flag = false;
					}
				}
				if (!flag)
				{
					val.Add("As all members aren't updated yet, retrying in 5 seconds", "WaitForClusterToBeReadyForRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 550).Commit();
					replicationStatusStorage.MaybeFlushStatusChanges();
					WorkerMonitor.Sleep(TimeSpan.FromSeconds(5.0));
				}
				else
				{
					val.Add("All cells are up to date", "WaitForClusterToBeReadyForRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 556);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return indexSystemMembers;
	}

	private void PropagateClusterStatesToMembers(IList<Cluster> clusters)
	{
		ClusterStateController controller = new ClusterStateController(this);
		foreach (string item in clusters.Select((Cluster cluster) => cluster.IndexSystemName).Distinct())
		{
			while (!UpdateClusters(controller, GetClustersForIndexSystem(item)))
			{
				((ILevelMessageLogger)log.TraceTag(2495308u, "PropagateClusterStatesToMembers", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 571)).Medium("Changes not propagated to all new cells yet, waiting 5 seconds and retrying.", new object[0]);
				WorkerMonitor.Sleep(TimeSpan.FromSeconds(5.0));
			}
		}
	}

	private string GetIndexSystemFromClusterList(IEnumerable<Cluster> clusterList)
	{
		List<string> list = clusterList.Select((Cluster c) => c.IndexSystemName).Distinct().ToList();
		if (list.Count != 1)
		{
			throw new InvalidOperationException("Expected all clusters in repartition to be from same index system, but got clusters from: " + string.Join(",", list));
		}
		return list.First();
	}

	public void EndRepartitioning(IList<Cluster> savedClusters, int firstNewFrag, int numReplicasPerCluster)
	{
		Verify.NotNull<IList<Cluster>>(savedClusters, "Need to know what clusters were repartitioned to detect index system");
		((ILevelMessageLogger)log.TraceTag(2397982u, "EndRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 592)).High("Finalizing repartition operation.", new object[0]);
		DateTime dateTime = DateTime.UtcNow.AddHours(1.0);
		foreach (Cluster savedCluster in savedClusters)
		{
			SetClusterPrimary(savedCluster.ClusterName, savedCluster.Primary);
		}
		List<Cluster> source = new List<Cluster>(savedClusters.Where((Cluster c) => c.FragmentIndex >= firstNewFrag));
		while (source.Any())
		{
			List<Cluster> list = source.Where((Cluster restoredCluster) => !InvalidateSecondaryMembersInCluster(restoredCluster, numReplicasPerCluster)).ToList();
			source = list;
			if (source.Any())
			{
				if (DateTime.UtcNow > dateTime)
				{
					((ILevelMessageLogger)log.TraceTag(2495309u, "EndRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 613)).High("Timeout during invalidation of cluster members.", new object[0]);
					throw new InvalidOperationException("Failed invalidating members at the end of repartitioning in 1 hour. Failing operation.");
				}
				TimeSpan timeSpan = TimeSpan.FromSeconds(10.0);
				((ILevelMessageLogger)log.TraceTag(2495310u, "EndRepartitioning", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 618)).High("Sleeping {0} milliseconds before retrying the invalidation of cluster members.", new object[1] { timeSpan.TotalMilliseconds });
				WorkerMonitor.Sleep(timeSpan);
			}
		}
		PropagateClusterStatesToMembers(savedClusters);
		Resume(GetIndexSystemFromClusterList(savedClusters));
	}

	private bool InvalidateSecondaryMembersInCluster(Cluster clusterToInvalidate, int numReplicasToInvalidate)
	{
		//IL_0110: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		((ILevelMessageLogger)log.TraceTag(2495311u, "InvalidateSecondaryMembersInCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 631)).Medium("Invalidating secondary members in cluster {0}.", new object[1] { clusterToInvalidate.ClusterName });
		Cluster val = Cluster(clusterToInvalidate.ClusterName);
		if (val == null || val.Members.Count < numReplicasToInvalidate)
		{
			((ILevelMessageLogger)log.TraceTag(2495312u, "InvalidateSecondaryMembersInCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 637)).High("Cluster {0} has {1} members when invalidating all secondary members while {2} was expected. Failing.", new object[3]
			{
				clusterToInvalidate.ClusterName,
				(val != null) ? val.Members.Count : 0,
				numReplicasToInvalidate
			});
			return false;
		}
		foreach (KeyValuePair<string, IClusterMember> member in val.Members)
		{
			if (!(member.Key != clusterToInvalidate.Primary))
			{
				continue;
			}
			while (true)
			{
				try
				{
					member.Value.MemberInvalidatedWithReason(new FailureCode(2495311, "Invalidating secondary members during repartitioning", (Severity)0));
				}
				catch (StaleServiceReferenceException ex)
				{
					StaleServiceReferenceException ex2 = ex;
					((ILevelMessageLogger)log.TraceTag(2495313u, "InvalidateSecondaryMembersInCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 658)).Medium("Got StaleServiceReferencException when invalidating member {0}. {1}.", new object[2] { member.Key, ex2 });
					return false;
				}
				catch (ServiceInvocationException)
				{
					((ILevelMessageLogger)log.TraceTag(2495314u, "InvalidateSecondaryMembersInCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 664)).Medium("Got ServiceInvocationException when invalidating member {0}. Retrying.", new object[1] { member.Key });
					continue;
				}
				break;
			}
		}
		while (!GetReplicationStatus(val).Equals(clusterToInvalidate.ReplicationStatus))
		{
			if (!SetAndWriteReplicationForCluster(val, clusterToInvalidate.ReplicationStatus))
			{
				replicationStatusStorage.MaybeFlushStatusChanges();
				WorkerMonitor.Sleep(TimeSpan.FromSeconds(5.0));
			}
		}
		return true;
	}

	private bool SetAndWriteReplicationForCluster(Cluster cluster, ClusterReplicationStatus status)
	{
		bool flag = replicationStatusStorage.TrySetStatus(cluster.IndexSystemName, cluster.ClusterName, status);
		bool flag2 = replicationStatusStorage.IsClusterUpdatePending(cluster.IndexSystemName, cluster.ClusterName);
		bool flag3 = flag && !flag2;
		if (flag3)
		{
			SetClusterReplication(cluster, status);
		}
		else
		{
			((ILevelMessageLogger)log.TraceTag(2426528u, "SetAndWriteReplicationForCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 698)).Medium("Replication status update is not yet finished for cluster {0} in {1}. (DidWriteReplication={2}, IsPendingUpdate={3})", new object[4] { cluster.ClusterName, cluster.IndexSystemName, flag, flag2 });
		}
		return flag3;
	}

	private bool UpdateClusters(ClusterStateController controller, IEnumerable<Cluster> updateClusters)
	{
		bool flag = true;
		foreach (Cluster updateCluster in updateClusters)
		{
			flag &= controller.ProcessCluster(Cluster(updateCluster.ClusterName));
		}
		return flag;
	}

	public void EndBackup(IList<Cluster> clusters)
	{
	}

	public void SetEndAllRunningBackupJobs(string indexSystemName, bool value)
	{
		lock (mutex)
		{
			if (allRunningBackupJobsShouldEnd.TryGetValue(indexSystemName, out var value2) && value2 == value)
			{
				return;
			}
			((ILevelMessageLogger)log.TraceTag(2397983u, "SetEndAllRunningBackupJobs", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 734)).High("Abort all running backup jobs set to {0} for index system {1}.", new object[2] { value, indexSystemName });
			allRunningBackupJobsShouldEnd[indexSystemName] = value;
			if (!value)
			{
				return;
			}
			List<Cluster> clustersForIndexSystem = GetClustersForIndexSystem(indexSystemName);
			foreach (Cluster item in clustersForIndexSystem)
			{
				foreach (KeyValuePair<string, IClusterMember> member in item.Members)
				{
					AbortRunningBackupRestoreJobs(member.Key, member.Value);
				}
			}
		}
	}

	public bool IsAllRunningBackupJobsBeingAborted(string indexSystemName)
	{
		lock (mutex)
		{
			bool value;
			return allRunningBackupJobsShouldEnd.TryGetValue(indexSystemName, out value) && value;
		}
	}

	public void LeaveNonPrimariesBehind(IList<Cluster> clustersToLeaveBehind)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		Verify.NotNull<IList<Cluster>>(clustersToLeaveBehind);
		bool flag = false;
		Dictionary<Cluster, ClusterReplicationStatus> dictionary = new Dictionary<Cluster, ClusterReplicationStatus>();
		foreach (Cluster cluster in clustersToLeaveBehind)
		{
			Cluster val = Cluster(cluster.ClusterName);
			if (val == null)
			{
				throw new ArgumentException("The cluster does not exist anymore. Failing leave-behind.");
			}
			dictionary.Add(val, new ClusterReplicationStatus((IList<string>)new string[1] { cluster.Primary }, (IList<string>)val.Members.Keys.Where((string member) => member != cluster.Primary).ToList()));
		}
		while (!flag)
		{
			flag = dictionary.Aggregate(seed: true, (bool current, KeyValuePair<Cluster, ClusterReplicationStatus> entry) => current && SetAndWriteReplicationForCluster(entry.Key, entry.Value));
			if (!flag)
			{
				((ILevelMessageLogger)log.TraceTag(2495315u, "LeaveNonPrimariesBehind", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 787)).Medium("Could not update all new cells, waiting 5 seconds and retrying.", new object[0]);
				replicationStatusStorage.MaybeFlushStatusChanges();
				WorkerMonitor.Sleep(TimeSpan.FromSeconds(5.0));
			}
		}
		PropagateClusterStatesToMembers(clustersToLeaveBehind);
	}

	public void ResumeClusteringIfPaused(string indexSystemName)
	{
		if (indexSystemChangeLockSet.IsPaused(indexSystemName))
		{
			indexSystemChangeLockSet.Resume(indexSystemName);
		}
	}

	public void EndRestore(IList<Cluster> clusters, bool allMembersRestored)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		lock (mutex)
		{
			((ILevelMessageLogger)log.TraceTag(2397984u, "EndRestore", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 808)).Medium("Finalizing restore operation.", new object[0]);
			if (clusters == null)
			{
				return;
			}
			foreach (Cluster cluster in clusters)
			{
				string clusterName = cluster.ClusterName;
				SetClusterPrimary(clusterName, cluster.Primary);
				if (allMembersRestored)
				{
					continue;
				}
				Cluster val = clusters.SingleOrDefault((Cluster c) => c.ClusterName == clusterName);
				if (val == null)
				{
					continue;
				}
				foreach (KeyValuePair<string, IClusterMember> member in val.Members)
				{
					if (member.Key != val.Primary)
					{
						InvalidateMember(member.Key, member.Value, new FailureCode(2397984, "Invalidating to finalize restore", (Severity)0));
					}
				}
			}
			Resume(GetIndexSystemFromClusterList(clusters));
		}
	}

	internal string GetPrimary(string cluster)
	{
		lock (mutex)
		{
			if (!clusters.TryGetValue(cluster, out var value))
			{
				return null;
			}
			return value.Primary;
		}
	}

	public IEnumerable<IndexClusterMemberInfo> GetMembersInIndexSystem(string indexSystem)
	{
		return (IEnumerable<IndexClusterMemberInfo>)(object)new IndexClusterMemberInfo[0];
	}

	public IEnumerable<IndexClusterMemberInfo> GetMembers(string cluster)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		lock (mutex)
		{
			if (!clusters.TryGetValue(cluster, out var value))
			{
				return new List<IndexClusterMemberInfo>();
			}
			List<IndexClusterMemberInfo> list = new List<IndexClusterMemberInfo>();
			foreach (KeyValuePair<string, IClusterMember> member in value.Members)
			{
				IndexingState indexingState = GetIndexingState(member.Key, member.Value);
				if (indexingState != null && value.MemberInfos.ContainsKey(member.Key))
				{
					IndexClusterMemberInfo val = new IndexClusterMemberInfo();
					val.Name = member.Key;
					val.Primary = member.Key == value.Primary;
					val.Host = value.MemberInfos[member.Key].HostIp;
					val.IndexSystemName = value.IndexSystemName;
					val.IndexingState = indexingState;
					list.Add(val);
				}
			}
			return list;
		}
	}

	public void JoinCluster(string clusterName, string indexSystemName, string memberName, IClusterMember member)
	{
		//IL_007e: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		Verify.NotNull<string>(clusterName, "clusterName");
		Verify.NotNull<string>(indexSystemName, "indexSystemName");
		Verify.NotNull<string>(memberName, "memberName");
		Verify.NotNull<IClusterMember>(member, "member");
		ClusterMemberInfo val = null;
		try
		{
			val = member.MemberInfo;
		}
		catch (StaleServiceReferenceException)
		{
			((ILevelMessageLogger)log.TraceTag(2397985u, "JoinCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 910)).Monitorable("Stale service injected. Ignoring new cluster member: {0}", new object[1] { memberName });
			return;
		}
		catch (ServiceInvocationException ex2)
		{
			ServiceInvocationException ex3 = ex2;
			((ILevelMessageLogger)log.TraceTag(2397986u, "JoinCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 916)).Monitorable("Got service invocation on injected cluster member: " + memberName + ". Will retry later: " + ex3, new object[0]);
		}
		lock (mutex)
		{
			if (!clusters.TryGetValue(clusterName, out var value))
			{
				value = new Cluster(clusterName, indexSystemName);
				clusters[clusterName] = value;
			}
			if (value.IndexSystemName == null && val != null)
			{
				value.IndexSystemName = val.IndexSystem;
			}
			value.LastJoinedMemberUtc = DateTime.UtcNow;
			if (allRunningBackupJobsShouldEnd.TryGetValue(value.IndexSystemName, out var value2) && value2)
			{
				AbortRunningBackupRestoreJobs(memberName, member);
			}
			value.Members[memberName] = member;
			if (val != null)
			{
				value.MemberInfos[memberName] = val;
			}
			((ILevelMessageLogger)log.TraceTag(2397987u, "JoinCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 948)).High("Member {0} is joining cluster {1}. MemberInfo available: {2}", new object[3]
			{
				memberName,
				clusterName,
				val != null
			});
			Cluster obj = value;
			obj.SequenceId += 1;
		}
	}

	public void LeaveCluster(string clusterName, IEnumerable<KeyValuePair<string, IClusterMember>> members)
	{
		Verify.NotNull<string>(clusterName, "clusterName");
		Verify.NotNull<IEnumerable<KeyValuePair<string, IClusterMember>>>(members, "members");
		lock (mutex)
		{
			if (!clusters.TryGetValue(clusterName, out var value))
			{
				((ILevelMessageLogger)log.TraceTag(2398016u, "LeaveCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 964)).Monitorable("LeaveCluster: Unknown cluster {0} for members {1}", new object[2]
				{
					clusterName,
					members.Aggregate("", (string text, KeyValuePair<string, IClusterMember> member) => text + member.Key + " ")
				});
				return;
			}
			foreach (KeyValuePair<string, IClusterMember> member in members)
			{
				if (value.Members.ContainsKey(member.Key) && object.ReferenceEquals(value.Members[member.Key], member.Value))
				{
					if (value.Members.Remove(member.Key) && value.MemberInfos.Remove(member.Key))
					{
						((ILevelMessageLogger)log.TraceTag(2398017u, "LeaveCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 981)).High("Member {0} is leaving cluster {1}.", new object[2] { member.Key, clusterName });
						if (value.MemberInfos.Count == 0)
						{
							((ILevelMessageLogger)log.TraceTag(2398018u, "LeaveCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 984)).High("Removing cluster {0} because it has no more registered members.", new object[1] { clusterName });
							if (!clusters.Remove(clusterName))
							{
								((ILevelMessageLogger)log.TraceTag(2398019u, "LeaveCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 987)).Monitorable("Tried to remove cluster {0}, but didn't succeed.", new object[1] { clusterName });
							}
							recoveryLeaveBehindData.Remove(value);
						}
					}
					else
					{
						((ILevelMessageLogger)log.TraceTag(2398020u, "LeaveCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 995)).Unexpected("Unable to remove a cluster member that should exist {0}.", new object[1] { member.Key });
					}
				}
				else
				{
					((ILevelMessageLogger)log.TraceTag(2398021u, "LeaveCluster", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1001)).Monitorable("Trying to remove a member with name {0} that was already replaced by a newer member.", new object[1] { member.Key });
				}
			}
			Cluster obj = value;
			obj.SequenceId += 1;
		}
	}

	public void TryUpdateMemberInfo(string clusterName, string memberName)
	{
		//IL_0150: Expected O, but got Unknown
		Verify.NotNull<string>(clusterName, "clusterName");
		Verify.NotNull<string>(memberName, "memberName");
		Cluster value;
		IClusterMember value2;
		lock (mutex)
		{
			if (!clusters.TryGetValue(clusterName, out value))
			{
				((ILevelMessageLogger)log.TraceTag(2398022u, "TryUpdateMemberInfo", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1023)).Monitorable("TryUpdateMemberInfo: Unknown cluster {0}", new object[1] { clusterName });
				return;
			}
			if (!value.Members.TryGetValue(memberName, out value2))
			{
				((ILevelMessageLogger)log.TraceTag(2398023u, "TryUpdateMemberInfo", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1029)).Monitorable("TryUpdateMemberInfo: Unknown member {0}", new object[1] { memberName });
				return;
			}
		}
		try
		{
			ClusterMemberInfo memberInfo = value2.MemberInfo;
			lock (mutex)
			{
				value.MemberInfos[memberName] = memberInfo;
				Cluster obj = value;
				obj.SequenceId += 1;
			}
		}
		catch (StaleServiceReferenceException)
		{
			((ILevelMessageLogger)log.TraceTag(2398024u, "TryUpdateMemberInfo", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1045)).VerboseEx("Stale service when getting member info from {0}", new object[1] { memberName });
		}
		catch (ServiceInvocationException ex2)
		{
			ServiceInvocationException ex3 = ex2;
			((ILevelMessageLogger)log.TraceTag(2398025u, "TryUpdateMemberInfo", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1049)).High("Exception when getting member info from {0}. Will retry later: {1}", new object[2] { memberName, ex3 });
		}
	}

	public void RecoverySuggestLeaveBehind(Cluster cluster, IEnumerable<string> cellsToLeave, TimeSpan timeSpentWaiting)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		lock (mutex)
		{
			recoveryLeaveBehindData[cluster] = new MemberSynchronizationData().SetMembersPendingLast(cellsToLeave, timeSpentWaiting);
		}
	}

	public IndexingState PollIndexingState(Cluster cluster, IClusterMember clusterMember)
	{
		IndexingState indexingState = clusterMember.IndexingState;
		lock (mutex)
		{
			if (recoveryLeaveBehindData.TryGetValue(cluster, out var value))
			{
				((ILevelMessageLogger)log.TraceTag(7611159u, "PollIndexingState", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1070)).High("Adding recovery leave behind data ({0}) to indexing state for cluster: {1}.", new object[2] { value, cluster.ClusterName });
				indexingState.MemberSynchronizationData = indexingState.MemberSynchronizationData.AddMembersPendingLast((IEnumerable<string>)value.PendingLastGeneration, value.PendingWaitedTime);
				if (indexingState.MemberSynchronizationData.PrepareGenerationTimeout == TimeSpan.Zero)
				{
					((ILevelMessageLogger)log.TraceTag(7611160u, "PollIndexingState", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1078)).High("Adding fallback configuration {0}/{1} for optimistic/regular leave behind.", new object[2] { fallbackOptimisticTimeout, fallbackRegularTimeout });
					indexingState.MemberSynchronizationData = indexingState.MemberSynchronizationData.SetConfig(fallbackOptimisticTimeout, fallbackRegularTimeout);
				}
			}
		}
		return indexingState;
	}

	private static void AbortRunningBackupRestoreJobs(string memberName, IClusterMember member)
	{
		//IL_0043: Expected O, but got Unknown
		while (true)
		{
			try
			{
				member.AbortRunningBackupRestoreJobs();
				break;
			}
			catch (StaleServiceReferenceException)
			{
				((ILevelMessageLogger)log.TraceTag(2398026u, "AbortRunningBackupRestoreJobs", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1102)).Monitorable("Got stale service when trying to abort running backup/restore jobs on member {0}. Ignoring", new object[1] { memberName });
				break;
			}
			catch (ServiceInvocationException ex2)
			{
				ServiceInvocationException ex3 = ex2;
				((ILevelMessageLogger)log.TraceTag(2398027u, "AbortRunningBackupRestoreJobs", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1109)).Monitorable("Got service invocation exception when trying to abort running backup/restore jobs on member {0}. Will retry: {1}", new object[2] { memberName, ex3 });
			}
			Thread.Sleep(300);
		}
	}

	private static void InvalidateMember(string memberName, IClusterMember member, FailureCode reason)
	{
		//IL_0044: Expected O, but got Unknown
		while (true)
		{
			try
			{
				member.MemberInvalidatedWithReason(reason);
				break;
			}
			catch (StaleServiceReferenceException)
			{
				((ILevelMessageLogger)log.TraceTag(2398028u, "InvalidateMember", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1129)).Monitorable("Got stale service when trying to invalidate member {0}. Ignoring", new object[1] { memberName });
				break;
			}
			catch (ServiceInvocationException ex2)
			{
				ServiceInvocationException ex3 = ex2;
				((ILevelMessageLogger)log.TraceTag(2398029u, "InvalidateMember", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1135)).Monitorable("Got service invocation exception when trying to invalidate member {0}. Will retry: {1}", new object[2] { memberName, ex3 });
			}
			Thread.Sleep(300);
		}
	}

	private static IndexingState GetIndexingState(string memberName, IClusterMember member)
	{
		//IL_0046: Expected O, but got Unknown
		while (true)
		{
			try
			{
				return member.IndexingState;
			}
			catch (StaleServiceReferenceException)
			{
				((ILevelMessageLogger)log.TraceTag(2398030u, "GetIndexingState", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1153)).Monitorable("Got stale service when retrieving index state for member {0}. Ignoring", new object[1] { memberName });
				return null;
			}
			catch (ServiceInvocationException ex2)
			{
				ServiceInvocationException ex3 = ex2;
				((ILevelMessageLogger)log.TraceTag(2398031u, "GetIndexingState", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1159)).Monitorable("Got service invocation exception when retrieving index state for member {0}. Will retry: {1}", new object[2] { memberName, ex3 });
			}
			Thread.Sleep(300);
		}
	}

	private void Start()
	{
		if (isActive && !clusterStateWorkerManager.IsRunning())
		{
			clusterStateWorkerManager.Start(new DefaultClusteringPolicy(clusteringPolicyConfig, replicationStatusStorage, this, indexSystemChangeLockSet));
		}
	}

	private Action Stop()
	{
		if (!isActive && clusterStateWorkerManager.IsRunning())
		{
			return clusterStateWorkerManager.Stop();
		}
		return null;
	}

	internal void Activate()
	{
		lock (mutex)
		{
			isActive = true;
			Start();
		}
	}

	internal void Deactivate()
	{
		Action action;
		lock (mutex)
		{
			isActive = false;
			action = Stop();
		}
		action?.Invoke();
	}

	internal void Pause(string indexSystemName, string reason)
	{
		indexSystemChangeLockSet.Pause(indexSystemName, reason);
	}

	private void Resume(string indexSystemName)
	{
		indexSystemChangeLockSet.Resume(indexSystemName);
	}

	public ComponentHealthInfo GetComponentHealthInfo(bool verbose)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0176: Expected O, but got Unknown
		ComponentHealthInfo val = new ComponentHealthInfo();
		if (!isActive)
		{
			val.AddMessage("cluster_manager_not_active", (ItemSeverity)1, "Passive mode on secondary admin");
			return val;
		}
		IList<Cluster> list = Clusters;
		((ILevelMessageLogger)log.TraceTag(2398035u, "GetComponentHealthInfo", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1235)).High("Requesting HealthInfo", new object[0]);
		if (list.Count == 0)
		{
			val.AddMessage("no_clusters", (ItemSeverity)2, "No clusters defined");
		}
		foreach (Cluster item in list)
		{
			val.AddMessage("primary", item.ClusterName, (ItemSeverity)((item.Primary != null) ? 1 : 3), item.Primary ?? "No primary");
			val.AddMessage("members", item.ClusterName, (ItemSeverity)1, EnumerableHelper.ListString<string>((IEnumerable<string>)item.Members.Keys));
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			int num = int.MinValue;
			foreach (KeyValuePair<string, IClusterMember> member in item.Members)
			{
				IndexingState indexingState = GetIndexingState(member.Key, member.Value);
				if (indexingState != null)
				{
					if (indexingState.IsInvalid)
					{
						list3.Add(member.Key);
					}
					if (indexingState.SeedingState.SeedingSource != null)
					{
						list2.Add(member.Key);
					}
					num = Math.Max(num, indexingState.MemberCount);
				}
				try
				{
					_ = member.Value.MemberInfo;
				}
				catch (StaleServiceReferenceException ex)
				{
					StaleServiceReferenceException ex2 = ex;
					((ILevelMessageLogger)log.TraceTag(6136719u, "GetComponentHealthInfo", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\IndexClusterManagerService.cs", 1291)).High("Got stale exception for member {0}: {1}", new object[2] { member.Key, ex2 });
					list4.Add(member.Key);
				}
			}
			if (list4.Any())
			{
				val.AddMessage("stale", item.ClusterName, (ItemSeverity)2, EnumerableHelper.ListString<string>((IEnumerable<string>)list4));
			}
			if (list2.Count > 0)
			{
				val.AddMessage("seeding", item.ClusterName, (ItemSeverity)2, EnumerableHelper.ListString<string>((IEnumerable<string>)list2));
			}
			if (list3.Count > 0)
			{
				val.AddMessage("invalid", item.ClusterName, (ItemSeverity)2, EnumerableHelper.ListString<string>((IEnumerable<string>)list3));
			}
			if (item.ReplicationStatus != null)
			{
				IList<string> requiredSynchronizationMembers = item.ReplicationStatus.RequiredSynchronizationMembers;
				IList<string> permittedLeaveBehindMembers = item.ReplicationStatus.PermittedLeaveBehindMembers;
				val.AddMessage("in_sync", item.ClusterName, (ItemSeverity)((requiredSynchronizationMembers.Count == num || requiredSynchronizationMembers.Count > 1) ? 1 : 3), EnumerableHelper.ListString<string>((IEnumerable<string>)requiredSynchronizationMembers));
				val.AddMessage("left_behind", item.ClusterName, (ItemSeverity)((!permittedLeaveBehindMembers.Any()) ? 1 : 2), EnumerableHelper.ListString<string>((IEnumerable<string>)permittedLeaveBehindMembers));
			}
		}
		return val;
	}
}
