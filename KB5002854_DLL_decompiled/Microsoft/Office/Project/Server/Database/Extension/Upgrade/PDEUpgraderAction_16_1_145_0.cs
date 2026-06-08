using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.145.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_145_0 : PDEUpgraderAction
{
	public override string Description => "Remove WADMIN_GROUPINGGANTT_CACHE_VERSION column";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_145_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
