using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.90.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_90_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add sprocs to whether recipient subscribe alerts or has email";
}
