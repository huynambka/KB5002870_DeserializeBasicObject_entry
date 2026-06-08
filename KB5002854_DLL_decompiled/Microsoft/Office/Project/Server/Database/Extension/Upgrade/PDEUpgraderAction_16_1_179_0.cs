using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.179.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_179_0 : PDEUpgraderAction
{
	public override string Description => "Add CUSTOM_CONTOUR columns to MSP_ENGAGEMENTS parent table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_179_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
