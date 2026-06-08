using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.301.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_301_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Sproc to update REP.MSP_EpmTask TaskStatusManagerUID from PUB.MSP_ASSIGNMENTS when no change in PUB.MSP_TASKS";
}
