using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.95.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_95_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Properly handle cases where a lookup table is missing its header row";
}
