namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal interface IVariantConfiguration
{
	bool IsFeatureEnabled(string featureId);
}
