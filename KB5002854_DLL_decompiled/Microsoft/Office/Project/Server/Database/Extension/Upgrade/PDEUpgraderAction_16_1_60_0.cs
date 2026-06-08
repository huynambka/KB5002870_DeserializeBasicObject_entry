using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.60.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_60_0 : PDEUpgraderAction
{
	public override string Description => "Add new category permission and fix sprocs that reads localized strings from db";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_60_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
