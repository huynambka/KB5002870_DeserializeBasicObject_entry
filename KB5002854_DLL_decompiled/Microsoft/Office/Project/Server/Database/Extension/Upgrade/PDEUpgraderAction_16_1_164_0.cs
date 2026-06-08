using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.164.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_164_0 : PDEUpgraderAction
{
	public override string Description => "Delete FK_MSP_TASK_BASELINES_2_MSP_TASKS";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_164_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
