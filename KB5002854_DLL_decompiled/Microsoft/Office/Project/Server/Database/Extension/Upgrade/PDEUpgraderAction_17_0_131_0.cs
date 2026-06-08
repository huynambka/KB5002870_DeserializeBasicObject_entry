using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.131.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_131_0 : PDEUpgraderAction
{
	public override string Description => "Move some global project site settings to EPT";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_131_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
