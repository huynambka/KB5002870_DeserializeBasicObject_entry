using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.186.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_186_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_WEB_SP_QRY_ReadTimesheetsPendingApprovalCount to join with RESOURCES table to filter out pending approvals for deleted resources.";
}
