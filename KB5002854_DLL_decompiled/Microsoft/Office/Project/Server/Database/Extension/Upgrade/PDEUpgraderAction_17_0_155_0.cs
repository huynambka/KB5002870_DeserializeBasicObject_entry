using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.155.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_155_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Modified MSP_REPORTING_TS_GET_TIMESHEET_DATA and MSP_WEB_SP_QRY_UpdateTimesheetStatus";
}
