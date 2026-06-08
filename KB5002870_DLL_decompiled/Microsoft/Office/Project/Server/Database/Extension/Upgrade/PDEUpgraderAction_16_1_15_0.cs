using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.15.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_15_0 : PDEUpgraderAction
{
	public override string Description => "Delete garbage from MSP_WEB_SECURITY_CATEGORY_OBJECTS table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_15_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
