using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPSiteMapDatabaseAction : SPDatabaseWssAction
{
	protected SPSiteMapDatabase SiteMapDatabase => base.UpgradableObject as SPSiteMapDatabase;
}
