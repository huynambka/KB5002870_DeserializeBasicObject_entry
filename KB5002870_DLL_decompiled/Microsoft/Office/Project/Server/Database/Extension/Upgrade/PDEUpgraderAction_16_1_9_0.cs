using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.9.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_9_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix MSP_PLANNER_ReadResourceHired sproc to filter by RATE_TABLE correctly";
}
