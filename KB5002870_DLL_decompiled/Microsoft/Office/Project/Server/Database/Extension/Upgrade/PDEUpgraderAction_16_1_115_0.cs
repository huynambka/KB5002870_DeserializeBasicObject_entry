using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.115.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_115_0 : PDEUpgraderAction
{
	public override string Description => "Adds foreign keys to various TIMESHEET tables";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_115_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
