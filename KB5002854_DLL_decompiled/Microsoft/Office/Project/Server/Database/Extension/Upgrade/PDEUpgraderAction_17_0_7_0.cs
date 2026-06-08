using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.7.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_7_0 : PDEUpgraderAction
{
	public override string Description => "Update WGANTT_SCHEME_NAME to match pub store.";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_7_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
