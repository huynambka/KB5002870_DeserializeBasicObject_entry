using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.293.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_293_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update the way we are transferring timesheet data to reporting";
}
