using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.178.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_178_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Optimize MSP_REPORTING_GET_UPDATED_ASSIGNMENT_DATA_POST_REVISION_COUNTER";
}
