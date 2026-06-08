using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.126.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_126_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Updated sproc MSP_WEB_FN_SEC_GetAvailableScheduleWebpartViewsForProject.";
}
