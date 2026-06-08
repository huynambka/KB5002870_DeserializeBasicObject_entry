using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.54.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_54_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Improve perf of sproc MSP_Epm_SetTaskWorkCostByDay.";
}
