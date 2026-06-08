using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.299.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_299_0 : PDEUpgraderAction
{
	public override string Description => "Add indices IX_MSP_TIMESHEETS_TS_STATUS_ENUM, IX_MSP_TIMESHEET_ACTIONS_TS_ACTION_ENUM, IX_MSP_TIMESHEET_LINES_TS_LINE_STATUS, IX_MSP_TIMESHEET_ACTUALS_TS_ACT_START_DATE and IX_MSP_RESOURCES_RES_TIMESHEET_MGR_UID";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_299_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
