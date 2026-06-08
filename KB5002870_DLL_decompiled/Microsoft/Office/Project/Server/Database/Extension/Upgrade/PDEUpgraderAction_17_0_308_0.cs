using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.308.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_308_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Added new sproc to find out if a resource is member of any project or not";
}
