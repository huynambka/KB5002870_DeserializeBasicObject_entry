using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.198.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_198_0 : PDEUpgraderAction
{
	public override string Description => "Add index to MSP_PROJECT_RESOURCES.draft and MSP_PROJECT_CALENDARS.draft for faster table update based on RES_UID (CAL_UID)";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_198_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
