using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.SecureStoreService.Server.Upgrade;

[TargetSchemaVersion("16.0.2.0")]
internal class SecureStoreServiceDatabaseExtentionUnpartitionedSchemaUpgrader : SecureStoreServiceDatabaseExtensionUpgradeAction
{
	public override string Description => "Create the Secure Store unpartitioned schema in Content Database.";

	public override void Upgrade()
	{
		object upgradableObject = ((SPAction)this).UpgradableObject;
		SPContentDatabase database = (SPContentDatabase)((upgradableObject is SPContentDatabase) ? upgradableObject : null);
		SecureStoreServiceDatabaseExtension.ProvisionStartSchemaUnpartitioned(database);
	}
}
