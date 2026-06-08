using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.111.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_111_0 : PDEUpgraderAction
{
	public override string Description => "Localize MSP_WEB_SECURITY_GROUPS, _CATEGORIES, and _TEMPLATES on-the-fly";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_111_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
