using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.200.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_200_0 : PDEUpgraderAction
{
	public override string Description => "Add RES_REDACTION_STATE column to MSP_RESOURCES.pub, add new index to MSP_PROJECT_RESOURCES.pub and MSP_PROJECT_CALENDARS.pub for faster table update based on RES_UID (CAL_UID). Also added new table type for project calendar update.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_200_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
