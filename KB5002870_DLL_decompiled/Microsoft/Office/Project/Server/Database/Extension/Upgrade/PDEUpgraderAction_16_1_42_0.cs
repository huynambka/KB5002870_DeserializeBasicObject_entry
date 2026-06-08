using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.42.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_42_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix RDB SPROCS to use the right schema and TVFs";
}
