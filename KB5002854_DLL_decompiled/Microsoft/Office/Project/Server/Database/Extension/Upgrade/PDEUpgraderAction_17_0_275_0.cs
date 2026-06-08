using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.275.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_275_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Get task list sync info for the project, along with basic info";
}
