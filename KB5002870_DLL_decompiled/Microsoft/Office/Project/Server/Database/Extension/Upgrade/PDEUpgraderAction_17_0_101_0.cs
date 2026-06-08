using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.101.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_101_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_WEB_SP_QRY_PostUpdateTimesheet to update TASK_PUBLISHED_UID based on value from MSP_TASKS_SAVED joining with MSP_ASSIGNMENTS_SAVED.";
}
