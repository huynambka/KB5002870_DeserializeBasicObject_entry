using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.229.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_229_0 : PDEUpgraderAction
{
	public override string Description => "Add indexes to task and assignment custom field values in the draft store ";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_229_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
