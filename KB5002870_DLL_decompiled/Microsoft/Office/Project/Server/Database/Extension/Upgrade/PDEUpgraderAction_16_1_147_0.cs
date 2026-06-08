using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.147.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_147_0 : PDEUpgraderAction
{
	public override string Description => "Database changes for migrate resource plans";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_147_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
