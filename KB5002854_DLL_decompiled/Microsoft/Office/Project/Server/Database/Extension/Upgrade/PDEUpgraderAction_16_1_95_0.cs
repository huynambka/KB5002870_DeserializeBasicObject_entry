using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.95.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_95_0 : PDEUpgraderAction
{
	public override string Description => "Remove Org Permissions table and page from Versions store";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_95_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
