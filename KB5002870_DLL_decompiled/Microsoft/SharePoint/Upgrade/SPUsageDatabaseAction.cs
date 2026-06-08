using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPUsageDatabaseAction : SPDatabaseWssAction
{
	protected SPUsageDatabase UsageDatabase => base.UpgradableObject as SPUsageDatabase;
}
