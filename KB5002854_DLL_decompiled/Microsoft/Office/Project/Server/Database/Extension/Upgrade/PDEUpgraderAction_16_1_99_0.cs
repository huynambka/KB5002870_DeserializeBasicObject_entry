using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.99.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_99_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding indexed view and its use in security sprocs for perf";
}
