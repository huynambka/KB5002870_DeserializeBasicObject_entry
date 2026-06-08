using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.109.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_109_0 : UpdateIsDeletedColumnOnMspWebAdminTable
{
	public override string Description => "Update WADMIN_IS_DELETED column on MSP_WEB_ADMIN table based on SPSite state.";
}
