using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.208.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_208_0 : PDEUpgraderAction
{
	public override string Description => "Add index on MSP_ANALYSIS_PROJECT_REQUIREMENTS_BY_ROLE";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_208_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
