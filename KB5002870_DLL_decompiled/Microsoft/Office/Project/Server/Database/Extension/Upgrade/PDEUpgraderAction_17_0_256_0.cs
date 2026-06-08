using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.256.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_256_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Use member full values for custom fields";
}
