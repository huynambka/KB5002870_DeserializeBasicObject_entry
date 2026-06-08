using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.158.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_158_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_WEB_SP_QRY_GetAssnToAddToTimesheet_ByResUid with better joins and primary key";
}
