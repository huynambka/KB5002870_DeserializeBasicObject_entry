using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.165.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_1_165_0 : PDEUpgraderAction
{
	public override string Description => "Delete Engagement Data from MSP_ENGAGEMENTS, MSP_ENGAGEMENTSEGMENTS, and MSP_ENGAGEMENTCOMMENTS table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_16_1_165_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
