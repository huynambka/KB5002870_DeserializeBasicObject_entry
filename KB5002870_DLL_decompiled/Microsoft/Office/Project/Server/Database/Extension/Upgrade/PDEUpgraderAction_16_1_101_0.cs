using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.101.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_101_0 : PDEUpgraderAction
{
	public override string Description => "Removing ProjectDrilldown usage from ProjectCenter";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_101_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
