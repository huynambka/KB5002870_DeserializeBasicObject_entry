using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.SecureStoreService.Server.Upgrade;

[TargetSchemaVersion("16.0.5.0")]
internal class SecureStoreServiceDatabaseExtentionReplaceServiceDbSchemaUpgrader : SecureStoreServiceDatabaseExtensionUpgradeAction
{
	public override string Description => "Update Secure Store schema in Content Database: add 3 tables to store temporary data so that we can go through all the process without sevice db.";

	public override void Upgrade()
	{
		object upgradableObject = ((SPAction)this).UpgradableObject;
		SPContentDatabase database = (SPContentDatabase)((upgradableObject is SPContentDatabase) ? upgradableObject : null);
		SecureStoreServiceDatabaseExtension.ProvisionUpdateSchema(database);
	}
}
