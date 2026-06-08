using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.149.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_149_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Project hierarchy reporting publish ignores rev counter";
}
