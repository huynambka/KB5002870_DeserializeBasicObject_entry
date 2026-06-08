using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.85.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_85_0 : PDEUpgraderAction
{
	public override string Description => "(AzureDB only) replace the clustered index of MSP_QUEUE_PROJECT_GROUP table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_85_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
