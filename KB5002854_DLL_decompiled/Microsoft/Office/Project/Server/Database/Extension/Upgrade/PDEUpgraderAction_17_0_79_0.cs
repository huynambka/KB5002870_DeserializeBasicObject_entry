using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.79.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_79_0 : PDEUpgraderAction
{
	public override string Description => "Remove WADMIN_SERVER_FLAGS";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_79_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
