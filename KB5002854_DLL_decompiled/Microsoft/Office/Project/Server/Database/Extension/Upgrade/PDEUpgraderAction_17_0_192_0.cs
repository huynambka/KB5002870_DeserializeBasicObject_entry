using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.192.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_192_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Optimize MSP_WEB_SP_QRY_GetViewReportAndFieldsUserCanSeeForViewUID2 ";
}
