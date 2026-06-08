using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.262.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_262_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix export timesheets bug";
}
