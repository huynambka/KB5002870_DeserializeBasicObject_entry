using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.187.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_187_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add a sproc to read workflow instances for multiple projects in bulk";
}
