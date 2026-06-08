using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.300.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_300_0 : PDEUpgraderAction
{
	public override string Description => "Add an index to MSP_ASSIGNMENT_TRANSACTIONS and improve perf in MSP_WEB_SP_QRY_ReadAllStatusApprovalsForManager";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_300_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
