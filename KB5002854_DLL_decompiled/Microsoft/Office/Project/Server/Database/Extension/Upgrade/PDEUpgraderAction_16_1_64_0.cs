using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.64.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_64_0 : PDEUpgraderAction
{
	public override string Description => "Update sprocs for MSP_WEB_ADMIN caching support and add version column";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_64_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
