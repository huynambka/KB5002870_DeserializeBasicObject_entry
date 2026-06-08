using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.102.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_102_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update the sprocs for getting enterprise resources to return RES_REQUIRES_ENGAGEMENTS";
}
