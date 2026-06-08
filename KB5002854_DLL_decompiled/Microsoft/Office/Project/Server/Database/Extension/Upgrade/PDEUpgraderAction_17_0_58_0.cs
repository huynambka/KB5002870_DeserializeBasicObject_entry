using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.58.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_58_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove unused sproc MSP_ADMIN_ReadCategoryForProjectModePermissionSync";
}
