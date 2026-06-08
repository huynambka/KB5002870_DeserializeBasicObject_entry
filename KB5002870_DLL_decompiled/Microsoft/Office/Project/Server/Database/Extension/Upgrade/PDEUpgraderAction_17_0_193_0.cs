using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.193.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_193_0 : PDEUpgraderAction
{
	public override string Description => "Extend MSP_WEB_ADMIN table to store information for project web instance suspended/active subscription";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_193_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
