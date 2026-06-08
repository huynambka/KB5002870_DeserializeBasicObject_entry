using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.46.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_46_0 : PDEUpgraderAction
{
	public override string Description => "Improve queue sproc performance";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_46_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
