using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.78.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_78_0 : PDEUpgraderAction
{
	public override string Description => "Making WSS prepare job more efficient (and less likely to deadlock) by tuning sprocs and indexes.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_78_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
