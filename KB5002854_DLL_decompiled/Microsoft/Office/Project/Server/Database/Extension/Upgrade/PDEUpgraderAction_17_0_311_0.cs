using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.311.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_311_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add GetBasicProjectInfoWithNoLock to get Project Details";
}
