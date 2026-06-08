using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.157.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_157_0 : PDEUpgraderAction
{
	public override string Description => "Add MSP_TASK_PLAN_LINKS table and TaskPlanLinks.sproc.sql to support storing the link between Task and a Planner Plan.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_157_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
