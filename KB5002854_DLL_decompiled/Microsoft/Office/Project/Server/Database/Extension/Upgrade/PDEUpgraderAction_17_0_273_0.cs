using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.273.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_273_0 : PDEUpgraderAction
{
	public override string Description => "Update default value of WADMIN_MIN_WINPROJ_BUILD_NUMBERS for MSP_WEB_ADMIN as part of deprecating Project 2013 support";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_273_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
