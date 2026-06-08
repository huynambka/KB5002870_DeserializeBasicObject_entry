using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.108.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_108_0 : PDEUpgraderAction
{
	public override string Description => "Add WADMIN_AUTOPUBLISH column to MSP_WEB_ADMIN to enable project publishing after save.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_108_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
