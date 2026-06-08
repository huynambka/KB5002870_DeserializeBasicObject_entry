using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.130.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_130_0 : PDEUpgraderAction
{
	public override string Description => "Add a column to the MSP_PDP_INFO table to store the PDP Display Names";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_130_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
