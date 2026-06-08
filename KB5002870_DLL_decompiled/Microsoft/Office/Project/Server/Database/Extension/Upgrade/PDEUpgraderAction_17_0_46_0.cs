using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.46.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_46_0 : PDEUpgraderAction
{
	public override string Description => "Update various stored procedures to use UTC dates for fields in MSP_PROJECTS";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_46_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
