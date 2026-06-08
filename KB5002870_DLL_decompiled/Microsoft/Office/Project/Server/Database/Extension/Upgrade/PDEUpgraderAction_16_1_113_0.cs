using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.113.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_113_0 : PDEUpgraderAction
{
	public override string Description => "Add Project Sites Settings Page to Site Map";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_113_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
