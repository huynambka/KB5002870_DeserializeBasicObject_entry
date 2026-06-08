using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.109.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_109_0 : PDEUpgraderAction
{
	public override string Description => "Add ModifiedDate columns to tables and one time population of data from pubDB";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_109_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
