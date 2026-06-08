using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.246.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_246_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix MSP_WINPROJ_DELETE_OLD_PROJECT_RESOURCES to be transacted";
}
