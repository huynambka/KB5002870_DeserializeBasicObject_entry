using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.40.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_40_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add Visibility Project Task Count Analytic Sprocs";
}
