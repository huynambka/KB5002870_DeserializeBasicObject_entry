using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.246.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_246_0 : PDEUpgraderAction
{
	public override string Description => "Update MSP_ASSN_ENTERPRISE_ASSN_FINISH_DATE_RULE in MSP_ASSN_ENTERPRISE";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_246_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
