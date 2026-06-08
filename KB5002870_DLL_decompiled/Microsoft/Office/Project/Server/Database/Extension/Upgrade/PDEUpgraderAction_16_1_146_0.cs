using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.146.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_146_0 : PDEUpgraderAction
{
	public override string Description => "Add indexes and alter stored procedures to help Timesheet performance";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_146_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
