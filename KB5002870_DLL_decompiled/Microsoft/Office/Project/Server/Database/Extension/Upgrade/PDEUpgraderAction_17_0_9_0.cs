using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.9.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_9_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Extend object-level security in CSOM";
}
