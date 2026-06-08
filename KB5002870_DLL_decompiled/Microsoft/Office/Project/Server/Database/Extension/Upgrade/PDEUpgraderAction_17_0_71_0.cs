using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.71.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_71_0 : PDEUpgraderAction
{
	public override string Description => "Improve the performance of MSP_Epm_InsertByDay stored procedure";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_71_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
