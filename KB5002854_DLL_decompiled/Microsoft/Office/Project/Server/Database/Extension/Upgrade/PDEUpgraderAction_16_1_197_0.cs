using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.197.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_197_0 : PDEUpgraderAction
{
	public override string Description => "Re-adding foreign key FK_MSP_ASSIGNMENTS_SAVED_2_MSP_TASKS_SAVED to pub";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_197_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
