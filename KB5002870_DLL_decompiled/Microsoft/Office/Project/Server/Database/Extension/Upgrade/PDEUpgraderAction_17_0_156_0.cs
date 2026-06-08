using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.156.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_156_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Upgraded MSP_TS_SaveTimesheet2 to MSP_TS_SaveTimesheet3 and modified MSP_TS_ChangeTimesheetStatus";
}
