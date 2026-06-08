using Microsoft.Ceres.Flighting;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class VariantConfigurationWrapper : IVariantConfiguration
{
	public bool IsFeatureEnabled(string featureId)
	{
		return VariantConfiguration.IsFeatureEnabled(featureId);
	}
}
