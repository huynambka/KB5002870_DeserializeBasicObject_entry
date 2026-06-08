using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.88.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_88_0 : PDEUpgraderAction
{
	public override string Description => "Add Engagements fields and out of the box engagement views to view selection";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_88_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
