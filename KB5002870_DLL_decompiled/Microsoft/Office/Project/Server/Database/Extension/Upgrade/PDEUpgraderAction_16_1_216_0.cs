using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.216.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_216_0 : PDEUpgraderAction
{
	public override string Description => "Adding human readable project id to MSP_PROJECTS archive schema";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_216_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
