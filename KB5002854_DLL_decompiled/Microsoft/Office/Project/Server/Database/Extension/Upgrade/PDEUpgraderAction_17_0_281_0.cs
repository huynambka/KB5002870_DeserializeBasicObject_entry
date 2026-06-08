using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.281.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_281_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Get task list sync info for the project, along with basic info so we can avoid unnecessary operation during publish";
}
