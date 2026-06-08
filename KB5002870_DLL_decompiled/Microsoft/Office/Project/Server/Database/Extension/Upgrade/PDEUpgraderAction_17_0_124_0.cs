using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.124.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_124_0 : PDEUpgraderAction
{
	public override string Description => "Add TS_LINE_ADDED_IN_TS column to MSP_TIMESHEET_LINES table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_124_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
