using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.294.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_294_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update GetProjectsForResource sproc to skip the projects where the project summary task is locked";
}
