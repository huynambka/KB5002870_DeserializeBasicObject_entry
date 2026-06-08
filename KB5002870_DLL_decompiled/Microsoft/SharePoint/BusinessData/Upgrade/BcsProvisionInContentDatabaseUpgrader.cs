using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class BcsProvisionInContentDatabaseUpgrader : BdcDatabaseExtensionUpgradeAction
{
	public override string Description => "Create the BDC related schema in Content Database.";

	public override void Upgrade()
	{
		ULS.SendTraceTag(5571010u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Create BCS schema");
		SPContentDatabase database = base.UpgradableObject as SPContentDatabase;
		BdcDatabaseExtension bdcDatabaseExtension = new BdcDatabaseExtension();
		bdcDatabaseExtension.ProvisionLatestSchema(database);
	}
}
