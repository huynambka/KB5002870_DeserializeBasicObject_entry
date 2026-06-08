using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.247.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_247_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Read timesheet CF from reporting storage";
}
