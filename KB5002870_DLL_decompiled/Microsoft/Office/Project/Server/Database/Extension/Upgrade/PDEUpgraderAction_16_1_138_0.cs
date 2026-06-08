using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.138.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_138_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update rollup view for engagements";
}
