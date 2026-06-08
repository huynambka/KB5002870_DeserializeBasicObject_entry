using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.120.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_120_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update ReadAssignments to use assignment owner";
}
