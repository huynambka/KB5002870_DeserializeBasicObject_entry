using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.62.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_62_0 : PDEUpgraderAction
{
	public override string Description => "Add Report Center Home Page to Site Map";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_62_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
