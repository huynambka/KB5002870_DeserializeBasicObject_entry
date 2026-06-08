using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.153.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_153_0 : PDEUpgraderAction
{
	public override string Description => "Delete foreign key constraints from (draft) database if they exist.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_153_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
