using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.67.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_67_0 : PDEUpgraderAction
{
	public override string Description => "Update Quota limits for existing sites";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_67_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
