using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.230.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_230_0 : PDEUpgraderAction
{
	public override string Description => "Drop unused tables MSP_PORTFOLIO_MODELS, MSP_PORTFOLIO_MODEL_RESOURCES and MSP_PORTFOLIO_MODEL_PROJECTS";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_230_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
