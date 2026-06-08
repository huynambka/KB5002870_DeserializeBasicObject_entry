using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.65.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_65_0 : PDEUpgraderAction
{
	public override string Description => "One time population of ProjectLastPublishedDate column in RDBSCHEMA.MSP_EpmProject from PUBSCHEMA.MSP_PROJECTS";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_65_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
