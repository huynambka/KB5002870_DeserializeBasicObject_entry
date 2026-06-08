using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.142.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_142_0 : PDEUpgraderAction
{
	public override string Description => "Add constraints at (draft) database level to avoid data corruption.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_142_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
