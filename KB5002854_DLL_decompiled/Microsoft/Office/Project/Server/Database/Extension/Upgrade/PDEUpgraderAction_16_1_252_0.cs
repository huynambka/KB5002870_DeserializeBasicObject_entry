using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.252.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_252_0 : PDEUpgraderAction
{
	public override string Description => "Add Additional Column Pool Tables to the RDB";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_252_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
