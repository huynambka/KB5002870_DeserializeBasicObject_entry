using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.209.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_209_0 : EmptyDatabaseUpgrader
{
	public override string Description => "New sproc to export s data from pub store ";
}
