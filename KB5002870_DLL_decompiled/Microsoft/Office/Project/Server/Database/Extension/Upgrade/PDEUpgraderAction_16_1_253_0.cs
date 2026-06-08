using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.253.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_253_0 : PDEUpgraderAction
{
	public override string Description => "Add SiteId column and update primary keys for new tables in rep";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_253_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
