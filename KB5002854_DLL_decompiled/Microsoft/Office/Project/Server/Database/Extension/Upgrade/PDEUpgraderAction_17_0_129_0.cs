using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.129.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_129_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix MSP_WEB_SP_QRY_ReadTimesheetsPendingApproval to return timesheets in submitted or acceptable state";
}
