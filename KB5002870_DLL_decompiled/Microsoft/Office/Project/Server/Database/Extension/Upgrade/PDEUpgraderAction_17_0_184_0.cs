using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.184.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_184_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add a new stored procedure for removing duplicate projects from add row in timesheets";
}
