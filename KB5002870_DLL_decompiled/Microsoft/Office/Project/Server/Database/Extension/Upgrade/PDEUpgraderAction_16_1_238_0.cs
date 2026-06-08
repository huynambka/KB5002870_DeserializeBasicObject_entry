using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.238.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_238_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add Project ID to backup/restore";
}
