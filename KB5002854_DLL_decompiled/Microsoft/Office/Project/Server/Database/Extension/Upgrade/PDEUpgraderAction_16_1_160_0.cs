using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.160.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_160_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update SPROC MSP_WEB_QRY_GetViewReportsByType for nonexistent timesheets";
}
