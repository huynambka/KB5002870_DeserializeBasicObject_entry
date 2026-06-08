using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.136.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_136_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add MSP_RESOURCE_PLAN_ReadResourcePlanProjectIdsByResource sproc for finding projects whose resource plans have a resource.";
}
