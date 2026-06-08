using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.39.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_39_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix RDB Transfer issues in Content DB due to missing schema";
}
