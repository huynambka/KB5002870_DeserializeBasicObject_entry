using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.87.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_87_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Updating sproc MSP_WEB_SP_QRY_CreateSavedTasksForProject";
}
