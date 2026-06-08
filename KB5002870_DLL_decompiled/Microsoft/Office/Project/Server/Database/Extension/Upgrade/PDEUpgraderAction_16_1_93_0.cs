using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.93.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_93_0 : PDEUpgraderAction
{
	public override string Description => "Refresh functions and views whose cached representation may still depend on custom type Flag";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_93_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
