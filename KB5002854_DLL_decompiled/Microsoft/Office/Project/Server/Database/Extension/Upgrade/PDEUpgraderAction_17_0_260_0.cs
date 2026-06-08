using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.260.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_260_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Edit user settings sproc to avoid exporting the same data twice";
}
