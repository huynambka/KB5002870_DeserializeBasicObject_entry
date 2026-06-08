using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.68.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_68_0 : EmptyDatabaseUpgrader
{
	public override string Description => "return RES_REQUIRES_ENGAGEMENTS from various sprocs";
}
