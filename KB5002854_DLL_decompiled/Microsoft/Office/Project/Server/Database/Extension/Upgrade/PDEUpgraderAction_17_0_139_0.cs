using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.139.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_139_0 : PDEUpgraderAction
{
	public override string Description => "Use project site settings stored in EPT instead of global";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_139_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
