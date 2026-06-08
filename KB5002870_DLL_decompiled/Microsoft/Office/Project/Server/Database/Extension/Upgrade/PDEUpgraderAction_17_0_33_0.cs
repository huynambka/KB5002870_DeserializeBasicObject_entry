using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.33.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_33_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_REPORTING_GET_*_TASK_DATA_POST_REVISION_COUNTER";
}
