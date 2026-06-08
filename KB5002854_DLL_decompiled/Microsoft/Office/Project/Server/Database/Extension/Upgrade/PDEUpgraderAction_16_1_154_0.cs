using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.154.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_154_0 : PDEUpgraderAction
{
	public override string Description => "User Sync QFE ports from 15";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_154_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
