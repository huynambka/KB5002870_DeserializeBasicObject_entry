using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.53.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_53_0 : PDEUpgraderAction
{
	public override string Description => "Add the Resource Management tables and views";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_53_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
