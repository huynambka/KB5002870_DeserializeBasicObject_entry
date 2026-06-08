using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.36.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_36_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add new MSP_TASKS_PROJECT_SUMMARY_VIEW and MSP_TASK_CUSTOM_FIELD_VALUES_PROJECT_SUMMARY_VIEW to fix ProjectCenter perf problem with large MSP_TASKS table.";
}
