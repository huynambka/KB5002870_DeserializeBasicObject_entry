using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.89.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_89_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix MSP_WEB_SP_QRY_GetEligibleProjectsToPopulateTS to include projects with tasks that the resource has just self-assigned in the timesheet.";
}
