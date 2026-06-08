using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.34.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_34_0 : PDEUpgraderAction
{
	public override string Description => "Add cost and work columns to table MSP_EpmTaskByDay";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_34_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
