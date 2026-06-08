using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.55.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_55_0 : PDEUpgraderAction
{
	public override string Description => "Add RES_REQUIRES_ENGAGEMENTS column to MSP_RESOURCES";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_55_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
