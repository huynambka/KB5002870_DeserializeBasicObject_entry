using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.269.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_269_0 : PDEUpgraderAction
{
	public override string Description => "Add some indexes to pjpub tables to speed up project perf";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_269_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
