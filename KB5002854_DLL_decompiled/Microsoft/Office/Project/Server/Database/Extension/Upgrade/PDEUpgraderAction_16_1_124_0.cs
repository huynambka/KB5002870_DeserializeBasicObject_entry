using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.124.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_124_0 : EmptyDatabaseUpgrader
{
	public override string Description => "New stored procedures for analyticsl and diagnostics data providers";
}
