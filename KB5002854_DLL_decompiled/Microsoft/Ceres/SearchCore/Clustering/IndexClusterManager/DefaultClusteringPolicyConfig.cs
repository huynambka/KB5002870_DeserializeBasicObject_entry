using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class DefaultClusteringPolicyConfig : IDefaultClusteringPolicyConfig
{
	internal ISchemaCatalog SchemaCatalog { private get; set; }

	public Severity InvalidateMembersMoreCriticalThan
	{
		get
		{
			if (VariantConfiguration.IsFeatureEnabled((ExpFeatureId)59))
			{
				return (Severity)255;
			}
			return (Severity)0;
		}
	}

	public bool IsPaused(string indexSystem)
	{
		ISchemaCatalog schemaCatalog = SchemaCatalog;
		if (schemaCatalog != null)
		{
			return schemaCatalog.IsPaused(indexSystem);
		}
		return false;
	}
}
