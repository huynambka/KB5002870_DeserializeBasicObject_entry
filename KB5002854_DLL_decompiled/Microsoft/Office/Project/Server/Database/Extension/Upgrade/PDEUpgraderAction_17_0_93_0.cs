using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.93.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_93_0 : PDEUpgraderAction
{
	public override string Description => "Add ASSN_TRANS_UID column to MSP_TIMESHEET_LINES for resolving the timesheet concurrency issue";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_93_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
