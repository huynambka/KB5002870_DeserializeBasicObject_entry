using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.85.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_85_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add sprocs to read cumulative bytes used in EntityLinks by entity and to support project delete and publish operations";
}
