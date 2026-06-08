using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.90.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_90_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adds foreign keys to various TIMESHEET tables";
}
