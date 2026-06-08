using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.98.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_98_0 : PDEUpgraderAction
{
	public override string Description => "TeamTasks add support for multiassign";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_98_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
