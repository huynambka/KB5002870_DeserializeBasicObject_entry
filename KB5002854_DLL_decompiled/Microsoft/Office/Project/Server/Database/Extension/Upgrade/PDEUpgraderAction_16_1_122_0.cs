using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.122.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_122_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Improve PDP Load Perf";
}
