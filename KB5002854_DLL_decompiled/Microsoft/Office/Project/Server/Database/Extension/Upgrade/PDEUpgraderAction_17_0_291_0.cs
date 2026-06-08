using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.291.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_291_0 : PDEUpgraderAction
{
	public override string Description => "Add an index to pjpub timesheets table to speed up views perf";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_291_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
