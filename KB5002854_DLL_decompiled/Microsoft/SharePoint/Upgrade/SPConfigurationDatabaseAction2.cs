using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPConfigurationDatabaseAction2 : SPDatabaseWssAction
{
	protected SPConfigurationDatabase ConfigurationDatabase => base.UpgradableObject as SPConfigurationDatabase;
}
