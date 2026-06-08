using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.67.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_67_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_REPORTING_TS_GET_TIMESHEET_DATA to return TimesheetStatusID and MSP_TS_SaveTimesheet2 to use it";
}
