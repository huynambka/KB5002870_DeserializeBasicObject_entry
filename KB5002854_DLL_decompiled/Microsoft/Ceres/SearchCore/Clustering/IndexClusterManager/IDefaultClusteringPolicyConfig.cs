using Microsoft.Ceres.SearchCore.Admin;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal interface IDefaultClusteringPolicyConfig
{
	Severity InvalidateMembersMoreCriticalThan { get; }

	bool IsPaused(string indexSystem);
}
