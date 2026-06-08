using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.70.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_70_0 : PDEUpgraderAction
{
	public override string Description => "Add a DRAFT_CUSTOM_CONTOUR column, a SubmitEngagements sproc, a sproc that reads just metadata for engagements by project list";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_70_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
