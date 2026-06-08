using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.277.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_277_0 : PDEUpgraderAction
{
	public override string Description => "Tuning the performance of MSP_PUBLISH_ASSIGNMENTS_SUBMITTED_DELETES";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_277_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
