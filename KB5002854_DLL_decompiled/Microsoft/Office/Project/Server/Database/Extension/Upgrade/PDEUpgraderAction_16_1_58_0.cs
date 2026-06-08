using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.58.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_58_0 : PDEUpgraderAction
{
	public override string Description => "Add ResourceRequiresEngagements column to MSP_EpmResource parent table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_58_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
