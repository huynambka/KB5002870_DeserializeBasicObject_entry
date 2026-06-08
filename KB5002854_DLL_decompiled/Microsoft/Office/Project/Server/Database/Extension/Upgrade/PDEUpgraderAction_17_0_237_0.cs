using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.237.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_237_0 : PDEUpgraderAction
{
	public override string Description => "Add some indexes to pjdraft.MSP_ASSIGNMENTS table and pjdraft.MSP_TASKS. Delete redundant index from pjdraft.MSP_ASSIGNMENTS";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_237_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
