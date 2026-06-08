using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class FaultToleranceEventController
{
	private readonly IDictionary<Tuple<string, string>, DateTime> badClusters = new Dictionary<Tuple<string, string>, DateTime>();

	private readonly IClusterManagerTraceEvents events;

	private readonly IDefaultClusteringPolicyConfig config;

	private readonly IClock clock;

	private readonly IIndexSystemChangeLockSet indexSystemChangeLockSet;

	private bool hasSignaledLossOfFaultTolerance = true;

	public TimeSpan GracePeriod { get; set; }

	public FaultToleranceEventController(IClusterManagerTraceEvents events, IDefaultClusteringPolicyConfig config, IClock clock, IIndexSystemChangeLockSet indexSystemChangeLockSet)
	{
		this.events = events;
		this.config = config;
		this.clock = clock;
		this.indexSystemChangeLockSet = indexSystemChangeLockSet;
	}

	public void ProcessFaultToleranceStatus(IEnumerable<Cluster> clusters, ClusterStateMap clusterStates)
	{
		DateTime currentTime = clock.UtcNow;
		foreach (Cluster cluster2 in clusters)
		{
			Cluster cluster = cluster2;
			indexSystemChangeLockSet.AquireLockAndRun(cluster.IndexSystemName, delegate
			{
				Tuple<string, string> key = Tuple.Create(cluster.IndexSystemName, cluster.ClusterName);
				IndexClusterState ifExisting = clusterStates.GetIfExisting(cluster.GetId());
				if (ClusterHasFaultTolerance(cluster, ifExisting) || config.IsPaused(cluster.IndexSystemName))
				{
					badClusters.Remove(key);
				}
				else if (!badClusters.ContainsKey(key))
				{
					badClusters.Add(key, currentTime);
				}
			});
		}
		if (badClusters.Count == 0)
		{
			if (hasSignaledLossOfFaultTolerance)
			{
				hasSignaledLossOfFaultTolerance = false;
				events.RegainedFaultTolerance();
			}
		}
		else if (badClusters.Any((KeyValuePair<Tuple<string, string>, DateTime> badCluster) => currentTime >= badCluster.Value + GracePeriod) && !hasSignaledLossOfFaultTolerance)
		{
			hasSignaledLossOfFaultTolerance = true;
			events.MissingFaultTolerance(CreateFaultToleranceDescription(clusterStates));
		}
	}

	private string CreateFaultToleranceDescription(ClusterStateMap clusterStates)
	{
		Dictionary<string, List<Tuple<string, DateTime>>> dictionary = new Dictionary<string, List<Tuple<string, DateTime>>>();
		foreach (KeyValuePair<Tuple<string, string>, DateTime> badCluster in badClusters)
		{
			if (!dictionary.TryGetValue(badCluster.Key.Item1, out var value))
			{
				value = new List<Tuple<string, DateTime>>();
				dictionary.Add(badCluster.Key.Item1, value);
			}
			value.Add(Tuple.Create(badCluster.Key.Item2, badCluster.Value));
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, List<Tuple<string, DateTime>>> item in dictionary.OrderByDescending((KeyValuePair<string, List<Tuple<string, DateTime>>> system) => system.Value.Max((Tuple<string, DateTime> cluster) => cluster.Item2)))
		{
			List<string> list2 = new List<string>();
			foreach (Tuple<string, DateTime> item2 in item.Value.OrderByDescending((Tuple<string, DateTime> c) => c.Item2))
			{
				string text = "null";
				IndexClusterState ifExisting = clusterStates.GetIfExisting(new ClusterId(item.Key, item2.Item1));
				if (ifExisting != null)
				{
					text = string.Join(", ", ifExisting.Select((KeyValuePair<string, ClusterMemberState> s) => s.Key + " => " + s.Value.State));
				}
				list2.Add(string.Format(CultureInfo.InvariantCulture, "{0} since: {1}, current state: <{2}>", new object[3] { item2.Item1, item2.Item2, text }));
			}
			list.Add(string.Format(CultureInfo.InvariantCulture, "{0}: [{1}]", new object[2]
			{
				item.Key,
				string.Join(",", list2)
			}));
		}
		return string.Format(CultureInfo.InvariantCulture, "Index systems has been out of fault tolerance for more than {0} minutes. {1}", new object[2]
		{
			GracePeriod.TotalMinutes,
			string.Join(", ", list)
		});
	}

	internal static bool ClusterHasFaultTolerance(Cluster cluster, IndexClusterState clusterState)
	{
		if (clusterState == null || clusterState.Count == 0)
		{
			return false;
		}
		int num = Math.Min(2, clusterState.HeardOfMemberCount);
		if (cluster.ReplicationStatus == null || cluster.ReplicationStatus.RequiredSynchronizationMembers.Count < num)
		{
			return false;
		}
		IEnumerable<string> keys = clusterState.Keys;
		IList<string> requiredSynchronizationMembers = cluster.ReplicationStatus.RequiredSynchronizationMembers;
		if (keys.Where(requiredSynchronizationMembers.Contains).Count() < num)
		{
			return false;
		}
		return true;
	}
}
