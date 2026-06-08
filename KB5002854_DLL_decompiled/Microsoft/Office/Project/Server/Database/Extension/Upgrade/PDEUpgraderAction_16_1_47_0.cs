using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.47.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_47_0 : EmptyDatabaseUpgrader
{
	public override string Description => "MSP_WINPROJ_DELETE_OLD_PROJECT_RESOURCES was deleting resources from all projects";
}
