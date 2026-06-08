using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.312.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_312_0 : PDEUpgraderAction
{
	public override string Description => "Drop IX_MSP_PROJECTS_BY_WRES in Ver DB to avoid deadlock condition during Backup and Restore job";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_312_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
