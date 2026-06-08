using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.220.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_220_0 : PDEUpgraderAction
{
	public override string Description => "Add new index for WssDeliverable,WssDocument,WssIssue and WssRisk tables for updating resource name faster from those reporting tables.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_220_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
