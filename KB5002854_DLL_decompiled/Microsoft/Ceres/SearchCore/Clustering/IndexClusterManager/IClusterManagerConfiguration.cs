using Microsoft.Ceres.CoreServices.Services.Configuration;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

public interface IClusterManagerConfiguration
{
	[ConfigProperty(DefaultValue = null)]
	IClusterReplicationStatusConfiguration[] ReplicationStatus { get; }
}
