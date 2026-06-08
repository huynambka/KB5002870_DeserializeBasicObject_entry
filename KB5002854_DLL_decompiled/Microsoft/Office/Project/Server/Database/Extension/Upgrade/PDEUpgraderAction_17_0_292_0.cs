using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.292.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_292_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update usage of MSP_WEB_SP_QRY_UpdateCurrentTimesheetViewSet2 to MSP_WEB_SP_QRY_UpdateCurrentTimesheetViewSet3";
}
