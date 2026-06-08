using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.IndexController;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class ClusterStateReplicationStatusStorage : IClusterReplicationStatusStorage
{
	private sealed class Mutex
	{
	}

	private readonly ILogWriter log = Logs.Get(typeof(ClusterStateReplicationStatusStorage));

	private readonly object mutex = new Mutex();

	private readonly Action<IEnumerable<ClusterReplicationStateConfig>> maybeUpdateConfiguration;

	private readonly IDictionary<string, IDictionary<string, ClusterReplicationStatus>> store = new Dictionary<string, IDictionary<string, ClusterReplicationStatus>>();

	private readonly IDictionary<string, IDictionary<string, ClusterReplicationStatus>> pendingUpdates = new Dictionary<string, IDictionary<string, ClusterReplicationStatus>>();

	public IEnumerable<ClusterReplicationStateConfig> Config
	{
		get
		{
			List<ClusterReplicationStateConfig> list = new List<ClusterReplicationStateConfig>();
			lock (mutex)
			{
				foreach (KeyValuePair<string, IDictionary<string, ClusterReplicationStatus>> item in store)
				{
					foreach (KeyValuePair<string, ClusterReplicationStatus> item2 in item.Value)
					{
						list.Add(new ClusterReplicationStateConfig(item.Key, item2.Key, item2.Value.RequiredSynchronizationMembers.ToArray(), item2.Value.PermittedLeaveBehindMembers.ToArray()));
					}
				}
				return list;
			}
		}
	}

	public ClusterStateReplicationStatusStorage(Action<IEnumerable<ClusterReplicationStateConfig>> maybeUpdateConfiguration)
	{
		this.maybeUpdateConfiguration = maybeUpdateConfiguration;
	}

	public void Configure(IEnumerable<IClusterReplicationStatusConfiguration> configs)
	{
		lock (mutex)
		{
			foreach (IClusterReplicationStatusConfiguration item in configs ?? Enumerable.Empty<IClusterReplicationStatusConfiguration>())
			{
				UnsafeConfigureCluster(item);
				UnsafeRemovePendingConfigurations(item);
			}
		}
	}

	private void UnsafeRemovePendingConfigurations(IClusterReplicationStatusConfiguration config)
	{
		if (pendingUpdates.TryGetValue(config.IndexSystemName, out var value))
		{
			if (value.TryGetValue(config.ClusterName, out var value2) && (EnumerableHelper.IsUnorderedEqual<string>((IEnumerable<string>)value2.PermittedLeaveBehindMembers, config.MembersLeftBehind ?? new string[0]) || EnumerableHelper.IsUnorderedEqual<string>((IEnumerable<string>)value2.RequiredSynchronizationMembers, config.MembersInSync ?? new string[0])))
			{
				value.Remove(config.ClusterName);
				log.Info("No more pending replication status updates for cluster: {0} in {1}.", new object[2] { config.ClusterName, config.IndexSystemName });
			}
			if (value.Count < 1)
			{
				pendingUpdates.Remove(config.IndexSystemName);
				log.Info("No more pending replication status updates for index system: {0}.", new object[1] { config.IndexSystemName });
			}
		}
	}

	private void UnsafeConfigureCluster(IClusterReplicationStatusConfiguration config)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		if (!store.TryGetValue(config.IndexSystemName, out var value))
		{
			value = new Dictionary<string, ClusterReplicationStatus>();
			store.Add(config.IndexSystemName, value);
		}
		value[config.ClusterName] = new ClusterReplicationStatus((IList<string>)(config.MembersInSync ?? new string[0]), (IList<string>)(config.MembersLeftBehind ?? new string[0]));
	}

	public ClusterReplicationStatus GetStatus(string indexSystem, string cluster)
	{
		lock (mutex)
		{
			return UnsafeGetStatus(indexSystem, cluster);
		}
	}

	private ClusterReplicationStatus UnsafeGetStatus(string indexSystem, string cluster)
	{
		if (indexSystem == null || !store.TryGetValue(indexSystem, out var value))
		{
			return null;
		}
		if (cluster == null || !value.TryGetValue(cluster, out var value2))
		{
			return null;
		}
		return value2;
	}

	private ClusterReplicationStatus UnsafeGetUpdate(string indexSystem, string cluster)
	{
		if (!pendingUpdates.TryGetValue(indexSystem, out var value))
		{
			return null;
		}
		if (!value.TryGetValue(cluster, out var value2))
		{
			return null;
		}
		return value2;
	}

	public bool TrySetStatus(string indexSystem, string cluster, ClusterReplicationStatus status)
	{
		lock (mutex)
		{
			ClusterReplicationStatus val = UnsafeGetStatus(indexSystem, cluster);
			ClusterReplicationStatus val2 = UnsafeGetUpdate(indexSystem, cluster);
			if (val2 != null)
			{
				return val2.Equals(status);
			}
			if (val == null || !val.Equals(status))
			{
				if (!pendingUpdates.TryGetValue(indexSystem, out var value))
				{
					value = new Dictionary<string, ClusterReplicationStatus>();
					pendingUpdates.Add(indexSystem, value);
				}
				value.Add(cluster, status);
			}
		}
		return true;
	}

	public bool IsClusterUpdatePending(string indexSystemName, string clusterName)
	{
		lock (mutex)
		{
			if (!pendingUpdates.TryGetValue(indexSystemName, out var value))
			{
				return false;
			}
			return value.ContainsKey(clusterName);
		}
	}

	public void MaybeFlushStatusChanges()
	{
		lock (mutex)
		{
			if (!pendingUpdates.Any())
			{
				return;
			}
		}
		maybeUpdateConfiguration(GetPendingConfig());
	}

	private IEnumerable<ClusterReplicationStateConfig> GetPendingConfig()
	{
		List<ClusterReplicationStateConfig> list = new List<ClusterReplicationStateConfig>(Config);
		lock (mutex)
		{
			foreach (KeyValuePair<string, IDictionary<string, ClusterReplicationStatus>> pendingUpdate in pendingUpdates)
			{
				foreach (KeyValuePair<string, ClusterReplicationStatus> item in pendingUpdate.Value)
				{
					ClusterReplicationStatus value = item.Value;
					bool flag = false;
					foreach (ClusterReplicationStateConfig item2 in list)
					{
						if (item2.IndexSystemName == pendingUpdate.Key && item2.ClusterName == item.Key)
						{
							item2.MembersInSync = value.RequiredSynchronizationMembers.ToArray();
							item2.MembersLeftBehind = value.PermittedLeaveBehindMembers.ToArray();
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						list.Add(new ClusterReplicationStateConfig(pendingUpdate.Key, item.Key, value.RequiredSynchronizationMembers.ToArray(), value.PermittedLeaveBehindMembers.ToArray()));
					}
				}
			}
			return list;
		}
	}
}
