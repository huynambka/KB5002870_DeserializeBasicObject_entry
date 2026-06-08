using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.202.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_202_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Compare Project EPT info in Rdb vs. Pub";
}
