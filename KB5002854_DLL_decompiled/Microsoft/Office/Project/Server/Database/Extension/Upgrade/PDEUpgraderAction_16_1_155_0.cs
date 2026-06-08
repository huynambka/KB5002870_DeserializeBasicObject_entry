using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.155.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_155_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add SPROCs for Timesheets";
}
