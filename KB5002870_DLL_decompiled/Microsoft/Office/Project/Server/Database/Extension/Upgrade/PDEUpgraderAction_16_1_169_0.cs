using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.169.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_169_0 : PDEUpgraderAction
{
	public override string Description => "Add new utilization columns to published project tables";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_169_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
