using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.44.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_44_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_WEB_SP_QRY_PostUpdateTimesheet to set the MSP_TIMESHEET_LINES.TASK_PUBLISHED_UID from MSP_TASKS_SAVED.TASK_PUBLISHED_UID instead of MSP_ASSIGNMENTS.TASK_UID.";
}
