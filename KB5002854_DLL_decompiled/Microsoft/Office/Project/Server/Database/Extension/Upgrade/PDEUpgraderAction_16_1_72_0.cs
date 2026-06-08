using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.72.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_72_0 : PDEUpgraderAction
{
	public override string Description => "Delete unused MSP_SITEMAP_PERMISSIONS table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_72_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
