using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.295.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_295_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update Timesheet sproc for Turkish collation";
}
