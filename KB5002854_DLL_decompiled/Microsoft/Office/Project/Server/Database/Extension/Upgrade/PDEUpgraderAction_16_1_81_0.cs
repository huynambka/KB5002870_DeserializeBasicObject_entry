using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.81.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_81_0 : PDEUpgraderAction
{
	public override string Description => "General performance improvements for the Project Details page";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_81_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
