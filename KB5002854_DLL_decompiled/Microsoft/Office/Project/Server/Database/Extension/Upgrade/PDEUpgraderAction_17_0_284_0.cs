using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.284.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_284_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Optimize stored procedure MSP_Timesheet_ReadCustomFieldsForAssignments";
}
