using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.265.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_265_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Delete shadow table entries for Task Custom Field Value deletions after incremental reporting publish operation";
}
