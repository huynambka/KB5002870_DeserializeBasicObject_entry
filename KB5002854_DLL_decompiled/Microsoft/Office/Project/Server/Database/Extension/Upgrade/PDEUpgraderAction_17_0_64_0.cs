using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.64.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_17_0_64_0 : PDEUpgraderAction
{
	public override string Description => "Adding views to expose AssignmentAllUpdatesApplied and AssignmentUpdatesAppliedDate columns in Assignment entity and adding ProjectPublishDate to MSP_EpmProject table";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_64_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
