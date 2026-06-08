using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.40.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_40_0 : PDEUpgraderAction
{
	public override string Description => "Add Created Date to pjpub.MSP_WEB_SECURITY_PSMODE_PERMISSION_SYNC_STATES";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_40_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
