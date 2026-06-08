using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.172.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_172_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add MSP_WEB_SP_QRY_GetAssnToAddToTimesheetByPeriodUid";
}
