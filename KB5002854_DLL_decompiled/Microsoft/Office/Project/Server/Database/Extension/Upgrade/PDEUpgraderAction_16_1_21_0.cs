using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.21.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_21_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Updated MSP_WEB_SP_QRY_GetEligibleProjectsToPopulateTS sproc";
}
