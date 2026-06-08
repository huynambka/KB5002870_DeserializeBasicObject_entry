using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.235.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_235_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Get resource claim account by user identifier from Resources table";
}
