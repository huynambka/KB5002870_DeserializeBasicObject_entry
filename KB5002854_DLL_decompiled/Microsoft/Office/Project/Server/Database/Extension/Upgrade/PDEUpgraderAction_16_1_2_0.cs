using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.2.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_2_0 : PDEUpgraderAction
{
	public override string Description => "Fix index size limitation error by removing ProjectWorkspaceInternalHRef from index";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_2_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
