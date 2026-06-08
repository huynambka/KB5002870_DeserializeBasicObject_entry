using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.205.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_205_0 : EmptyDatabaseUpgrader
{
	public override string Description => "New sproc to export timesheet data from pub store ";
}
