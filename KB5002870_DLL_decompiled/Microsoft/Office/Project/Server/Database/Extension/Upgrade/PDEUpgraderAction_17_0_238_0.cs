using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.238.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_238_0 : EmptyDatabaseUpgrader
{
	public override string Description => "New sproc to export statusing history data from pub store ";
}
