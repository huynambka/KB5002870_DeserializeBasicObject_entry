using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.59.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_59_0 : PDEUpgraderAction
{
	public override string Description => "Add Resource Requires Engagements as a new field for views management";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_59_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
