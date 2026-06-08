using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.78.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_78_0 : PDEUpgraderAction
{
	public override string Description => "Delete unused column from MSP_WEB_ADMIN";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_78_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
