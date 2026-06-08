using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.116.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_116_0 : PDEUpgraderAction
{
	public override string Description => "Add date constraints to MSP_ASSN_ENTERPRISE date fields";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_116_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
