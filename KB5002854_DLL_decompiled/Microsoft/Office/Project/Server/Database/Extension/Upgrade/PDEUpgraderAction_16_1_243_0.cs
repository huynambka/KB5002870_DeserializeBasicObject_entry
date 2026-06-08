using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.243.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_243_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fixing casing issues with SiteId column in diagnostic queries";
}
