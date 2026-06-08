using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.121.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_121_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding a new sproc GetViewReportAndFieldsForTimesheetViewUIDWithFallback to load a timesheet view even if the default has been deleted";
}
