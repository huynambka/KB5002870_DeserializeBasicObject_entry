using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.161.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_161_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Include proposed bookings for Heatmap";
}
