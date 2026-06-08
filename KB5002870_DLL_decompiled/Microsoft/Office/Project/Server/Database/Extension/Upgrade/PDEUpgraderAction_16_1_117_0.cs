using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.117.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_117_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add MSP_ENGAGEMENTS_ROLLUP3_VIEW";
}
