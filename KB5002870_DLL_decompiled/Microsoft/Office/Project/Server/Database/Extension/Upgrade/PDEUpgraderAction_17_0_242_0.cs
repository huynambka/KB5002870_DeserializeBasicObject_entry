using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.242.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_242_0 : PDEUpgraderAction
{
	public override string Description => "Add OwnerUserClaimsAccount to MSP_WssIssue and MSP_WssRisk tables.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_242_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
