using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.242.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_242_0 : PDEUpgraderAction
{
	public override string Description => "Add the Project Identifier field to MSP_WEB_VIEW_FIELDS table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_242_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
