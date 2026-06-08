using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.86.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_86_0 : PDEUpgraderAction
{
	public override string Description => "Make correlation priority effectless.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_86_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
