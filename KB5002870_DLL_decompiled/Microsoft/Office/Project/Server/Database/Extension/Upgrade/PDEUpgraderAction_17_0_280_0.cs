using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.280.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_280_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Create MSP_TASKS_PROJECT_SUMMARY_VIEW which has project summary tasks only";
}
