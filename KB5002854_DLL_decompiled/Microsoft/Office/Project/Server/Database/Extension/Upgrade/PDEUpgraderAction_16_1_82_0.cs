using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.82.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_82_0 : PDEUpgraderAction
{
	public override string Description => "Add a unique constraint to prevent duplicate security groups from being created during SP Perm Mode sync";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_82_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
