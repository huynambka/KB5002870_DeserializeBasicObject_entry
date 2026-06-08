using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.94.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_94_0 : PDEUpgraderAction
{
	public override string Description => "Remove Org Permissions table and page from Published store";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_94_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
