using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.249.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_249_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add ReadEngagementProjects Sproc for Optimizer to respect engagements";
}
