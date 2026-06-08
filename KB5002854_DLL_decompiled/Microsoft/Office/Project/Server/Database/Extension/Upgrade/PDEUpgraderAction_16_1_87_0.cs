using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.87.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_87_0 : EmptyDatabaseUpgrader
{
	public override string Description => "General performance improvements for the Project Details page - round 2";
}
