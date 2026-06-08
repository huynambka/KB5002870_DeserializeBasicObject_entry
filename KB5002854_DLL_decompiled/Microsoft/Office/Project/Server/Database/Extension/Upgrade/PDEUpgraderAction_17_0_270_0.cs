using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.270.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_270_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Delete shadow table entries for Resource Custom Field Value deletions after incremental reporting publish operation";
}
