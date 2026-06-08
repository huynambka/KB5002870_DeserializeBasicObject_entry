using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.170.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_170_0 : PDEUpgraderAction
{
	public override string Description => "Add new utilization columns to version project tables";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_170_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
