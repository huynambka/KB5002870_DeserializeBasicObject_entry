using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.79.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_79_0 : EmptyDatabaseUpgrader
{
	public override string Description => "(Reverted) Make correlation priority effectless.";
}
