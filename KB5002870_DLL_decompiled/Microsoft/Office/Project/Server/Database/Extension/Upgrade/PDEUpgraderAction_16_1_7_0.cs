using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.7.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_7_0 : PDEUpgraderAction
{
	public override string Description => "Delete timestamp columns from Project database";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_7_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
