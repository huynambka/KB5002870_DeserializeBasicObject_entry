using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.215.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_215_0 : PDEUpgraderAction
{
	public override string Description => "Adding human readable project id and configuration to pub schema";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_215_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
