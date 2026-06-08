using Microsoft.Ceres.CoreServices.Services.Configuration;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember;

public interface IIndexClusteringMemberConfig
{
	[ConfigProperty(DefaultValue = null)]
	string ClusterName { get; }

	[ConfigProperty(DefaultValue = null)]
	string IndexSystem { get; }

	[ConfigProperty(DefaultValue = IndexSystemType.Unknown)]
	IndexSystemType IndexSystemType { get; }

	[ConfigProperty(DefaultValue = null)]
	string IndexCell { get; }

	[ConfigProperty(DefaultValue = 0)]
	int PhysicalIndexPartitionOrdinal { get; }

	[ConfigProperty(DefaultValue = 0)]
	int IndexSystemOrdinal { get; }

	[ConfigProperty(DefaultValue = 1)]
	int ClusterMemberCount { get; }

	[ConfigProperty(DefaultValue = 0)]
	int IndexSequence { get; }
}
