using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.182.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_182_0 : PDEUpgraderAction
{
	public override string Description => "Adding foreign key FK_MSP_TIMESHEET_VIEW_REPORTS_FIELDS_2_MSP_TIMESHEET_VIEW_REPORTS to pub";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_182_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
