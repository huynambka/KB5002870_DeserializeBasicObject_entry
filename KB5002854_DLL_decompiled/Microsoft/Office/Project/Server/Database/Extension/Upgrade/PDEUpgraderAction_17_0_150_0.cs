using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.150.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_150_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Project hierarchy reporting publish ignores rev counter";
}
