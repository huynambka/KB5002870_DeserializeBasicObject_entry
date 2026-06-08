using Microsoft.Ceres.Flighting;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember;

internal class IndexClusteringMemberFlighting : IIndexClusteringMemberFlighting
{
	public bool InvalidateSuspiciousIndexClusterMember => VariantConfiguration.IsFeatureEnabled((ExpFeatureId)59);
}
