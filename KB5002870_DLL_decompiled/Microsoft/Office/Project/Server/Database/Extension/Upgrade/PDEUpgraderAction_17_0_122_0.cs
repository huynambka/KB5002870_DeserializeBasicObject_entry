using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.122.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_122_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Added some TVFsWithNoLocks for core tables";
}
