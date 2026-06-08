using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.112.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_112_0 : PDEUpgraderAction
{
	public override string Description => "Extend MSP_WEB_ADMIN table to store information for PWA to SharePoint Task Sync Settings";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_112_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
