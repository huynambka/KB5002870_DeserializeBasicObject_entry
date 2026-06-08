using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.35.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_35_0 : PDEUpgraderAction
{
	public override string Description => "Recreate default constraint on TS_ACT_COMMENT of pub.MSP_TIMESHEET_ACTUALS without a name to match upgraded dbs with new dbs";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_35_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
