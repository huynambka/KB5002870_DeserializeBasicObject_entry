using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.16.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_16_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Performance improvements for timesheet reporting jobs";
}
