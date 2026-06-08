using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.217.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_217_0 : PDEUpgraderAction
{
	public override string Description => "Adding human readable project id the reporting schema";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_217_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
