using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.219.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_219_0 : PDEUpgraderAction
{
	public override string Description => "Remove FK from engagements tables and add new index for updating resource name faster from engagement and timesheet tables.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_219_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
