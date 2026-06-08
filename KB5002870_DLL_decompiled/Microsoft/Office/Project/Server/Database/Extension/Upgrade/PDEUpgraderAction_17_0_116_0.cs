using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.116.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_116_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Modify Publish stored procedures which deal with shadow tables, replace INSERT with MERGE statements";
}
