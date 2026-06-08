using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.206.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_206_0 : EmptyDatabaseUpgrader
{
	public override string Description => "New sproc to export reporting data from pub store ";
}
