using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.123.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_123_0 : PDEUpgraderAction
{
	public override string Description => "Add Engagement Dialog to Site Map";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_123_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
