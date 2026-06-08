using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.8.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_8_0 : EmptyDatabaseUpgrader
{
	public override string Description => "RDBOnPremViews Part 2";
}
