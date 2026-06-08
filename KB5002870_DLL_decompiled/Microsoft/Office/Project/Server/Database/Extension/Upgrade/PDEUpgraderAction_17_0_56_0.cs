using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.56.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_56_0 : PDEUpgraderAction
{
	public override string Description => "Add a new column in MSP_ASSIGNMENT_TRANSACTIONS table to track the correlationUID used when we apply updates to the plan";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_56_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
