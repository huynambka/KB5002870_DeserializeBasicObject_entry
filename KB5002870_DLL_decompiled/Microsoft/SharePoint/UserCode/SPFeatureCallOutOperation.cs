namespace Microsoft.SharePoint.UserCode;

internal enum SPFeatureCallOutOperation
{
	FeatureInstalled,
	FeatureUninstalling,
	FeatureActivated,
	FeatureDeactivating,
	FeatureUpgrading,
	InvalidOperation
}
