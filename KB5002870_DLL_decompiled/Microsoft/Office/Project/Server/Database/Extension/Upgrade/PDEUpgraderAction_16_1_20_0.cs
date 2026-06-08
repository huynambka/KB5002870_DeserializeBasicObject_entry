using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.20.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_20_0 : PDEUpgraderAction
{
	public override string Description => "Fix identity column from MSP_EpmMetadataColumnPool 2";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_20_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
