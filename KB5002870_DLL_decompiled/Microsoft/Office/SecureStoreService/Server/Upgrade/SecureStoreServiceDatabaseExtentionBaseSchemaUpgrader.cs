using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.SecureStoreService.Server.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class SecureStoreServiceDatabaseExtentionBaseSchemaUpgrader : SecureStoreServiceDatabaseExtensionUpgradeAction
{
	public override string Description => "Create the Secure Store Service related schema in Content Database.";

	public override void Upgrade()
	{
		object upgradableObject = ((SPAction)this).UpgradableObject;
		SPContentDatabase database = (SPContentDatabase)((upgradableObject is SPContentDatabase) ? upgradableObject : null);
		SecureStoreServiceDatabaseExtension.ProvisionStartSchema(database);
	}
}
