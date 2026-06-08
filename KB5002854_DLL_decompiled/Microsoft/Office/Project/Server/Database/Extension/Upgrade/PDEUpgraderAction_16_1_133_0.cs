using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.133.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_133_0 : PDEUpgraderAction
{
	public override string Description => "Include SERVER_UID in IX_MSP_QUEUE_PROJECT_GROUP_GRP_QUEUE_STATE";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_133_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
