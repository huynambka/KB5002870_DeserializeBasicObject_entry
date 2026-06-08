using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.70.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_70_0 : PDEUpgraderAction
{
	public override string Description => "Disable table lock escalation on all Project Server tables";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_70_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
