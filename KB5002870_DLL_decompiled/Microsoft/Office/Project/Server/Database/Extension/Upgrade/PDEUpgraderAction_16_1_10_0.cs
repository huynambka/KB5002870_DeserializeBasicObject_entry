using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.10.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_10_0 : PDEUpgraderAction
{
	public override string Description => "Adding index on MSP_TIMESHEETS for TS_CREATOR_RES_UID";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_10_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
