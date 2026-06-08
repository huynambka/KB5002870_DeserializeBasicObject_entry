using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.123.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_123_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Modify MSP_Epm_SetTaskWorkCostByDaySummaries to filter on ProjectUID";
}
