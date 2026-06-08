using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.24.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_24_0 : PDEUpgraderAction
{
	public override string Description => "Add bit flags for PS timer jobs";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_24_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
