using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.120.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_120_0 : PDEUpgraderAction
{
	public override string Description => "Modify the list of status managers to ignore unassigned resources for user sync";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_120_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
