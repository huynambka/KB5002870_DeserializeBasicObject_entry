using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.127.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_127_0 : PDEUpgraderAction
{
	public override string Description => "Update clustered index for MSP_ENGAGEMENTS";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_127_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
