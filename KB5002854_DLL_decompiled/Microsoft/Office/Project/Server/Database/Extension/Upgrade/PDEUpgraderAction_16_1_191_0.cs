using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.191.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_191_0 : PDEUpgraderAction
{
	public override string Description => "Add new columns for Resource Plan Migration Error Handling";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_191_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
