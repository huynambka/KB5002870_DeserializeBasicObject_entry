using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.206.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_206_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding fixes for proposed engagement rollup on heatmap";
}
