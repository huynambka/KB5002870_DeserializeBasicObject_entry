using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.57.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_57_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_WEB_SP_QRY_StatusApprovalSetApplied to set the correlation id";
}
