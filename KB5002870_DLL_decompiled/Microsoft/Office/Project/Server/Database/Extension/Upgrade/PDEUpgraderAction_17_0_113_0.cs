using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.113.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_113_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove orphan task baseline data during project reporting publish.";
}
