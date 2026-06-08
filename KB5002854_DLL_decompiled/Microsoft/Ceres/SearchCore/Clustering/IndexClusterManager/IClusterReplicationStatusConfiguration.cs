using Microsoft.Ceres.CoreServices.Services.Configuration;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

public interface IClusterReplicationStatusConfiguration
{
	[ConfigProperty(DefaultValue = null)]
	string IndexSystemName { get; }

	[ConfigProperty(DefaultValue = null)]
	string ClusterName { get; }

	[ConfigProperty(DefaultValue = null)]
	string[] MembersInSync { get; }

	[ConfigProperty(DefaultValue = null)]
	string[] MembersLeftBehind { get; }
}
