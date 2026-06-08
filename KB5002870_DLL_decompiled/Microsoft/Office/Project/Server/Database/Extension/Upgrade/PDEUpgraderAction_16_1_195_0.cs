using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.195.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_195_0 : PDEUpgraderAction
{
	public override string Description => "Adding foreign keys for custom fields to pub";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_195_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
