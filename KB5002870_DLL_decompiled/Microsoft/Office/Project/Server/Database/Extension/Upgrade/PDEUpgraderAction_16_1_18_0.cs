using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.18.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_18_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix deadlock around MSP_QUEUE_PROJECT_GROUP.";
}
