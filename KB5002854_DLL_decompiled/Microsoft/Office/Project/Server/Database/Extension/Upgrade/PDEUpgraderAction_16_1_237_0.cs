using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.237.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_237_0 : PDEUpgraderAction
{
	public override string Description => "Dropping column CANCEL_ON_ERROR from table PUB.MSP_EVENT_HANDLERS";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_237_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
