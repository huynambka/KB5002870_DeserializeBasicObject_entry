using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.193.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_193_0 : PDEUpgraderAction
{
	public override string Description => "Email notification should be disabled by default";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_193_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
