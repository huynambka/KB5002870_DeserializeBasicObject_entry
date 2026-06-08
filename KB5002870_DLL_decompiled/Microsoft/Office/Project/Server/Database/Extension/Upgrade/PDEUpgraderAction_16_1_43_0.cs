using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.43.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_43_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add Close Tasks to Updates view to default category objects";
}
