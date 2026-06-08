using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.75.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_75_0 : PDEUpgraderAction
{
	public override string Description => "Removing user defined types from table definitions";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_75_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
