using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.296.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_296_0 : PDEUpgraderAction
{
	public override string Description => "Add a non clustered index to pjpub TIMESHEET_CUSTOM_FIELD_VALUES table to speed up the deletion of timesheets perf";

	private static string ScriptContents => PDEUpgraderAction.s_resourceManager.GetString("PDEUpgraderAction_17_0_296_0");

	public override void Upgrade()
	{
		ExecuteUpgraderSqlScript(ScriptContents);
	}
}
