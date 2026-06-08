using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.44.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_44_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Run PostUpgrade to create explicit statistics, and to disable AUTO_CREATE_STATISTICS";
}
