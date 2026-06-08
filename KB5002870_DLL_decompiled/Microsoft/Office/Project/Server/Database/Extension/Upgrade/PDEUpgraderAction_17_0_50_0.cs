using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.50.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_50_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update SQL contributing to slow performance in CSOM resource collection";
}
