using System.Collections.Generic;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class ClusterReplicationStateConfig : IClusterReplicationStatusConfiguration
{
	public string IndexSystemName { get; private set; }

	public string ClusterName { get; private set; }

	public string[] MembersInSync { get; set; }

	public string[] MembersLeftBehind { get; set; }

	public IDictionary<string, object> Config
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("IndexSystemName", IndexSystemName);
			dictionary.Add("ClusterName", ClusterName);
			dictionary.Add("MembersInSync", MembersInSync);
			dictionary.Add("MembersLeftBehind", MembersLeftBehind);
			return dictionary;
		}
	}

	public ClusterReplicationStateConfig(IClusterReplicationStatusConfiguration config)
		: this(config.IndexSystemName, config.ClusterName, config.MembersInSync, config.MembersLeftBehind)
	{
	}

	public ClusterReplicationStateConfig(string indexSystemName, string clusterName, string[] membersInSync, string[] membersLeftBehind)
	{
		IndexSystemName = indexSystemName;
		ClusterName = clusterName;
		MembersInSync = membersInSync;
		MembersLeftBehind = membersLeftBehind;
	}
}
