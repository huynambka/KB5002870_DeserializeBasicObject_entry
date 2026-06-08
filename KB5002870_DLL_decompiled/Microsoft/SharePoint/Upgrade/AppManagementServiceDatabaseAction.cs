using Microsoft.SharePoint.AppManagement;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class AppManagementServiceDatabaseAction : SPDatabaseWssAction
{
	protected AppManagementServiceDatabase AppManagementServiceDatabase => base.UpgradableObject as AppManagementServiceDatabase;
}
