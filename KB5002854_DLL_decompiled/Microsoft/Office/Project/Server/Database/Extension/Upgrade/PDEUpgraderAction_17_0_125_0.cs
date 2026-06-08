using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.125.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_125_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add new sproc MSP_WEB_SP_QRY_CheckSubmittedStatusApprovals";
}
