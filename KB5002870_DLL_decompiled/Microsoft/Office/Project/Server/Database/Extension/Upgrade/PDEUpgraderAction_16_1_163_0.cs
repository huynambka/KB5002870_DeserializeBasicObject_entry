using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.163.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_163_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add timesheet managers constraint to MSP_RESOURCES_GetResourceDeletionConstraints";
}
