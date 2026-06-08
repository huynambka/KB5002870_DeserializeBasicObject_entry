using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.69.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_69_0 : PDEUpgraderAction
{
	public override string Description => "Add missing index for MSP_TASKS_SAVED";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_69_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
