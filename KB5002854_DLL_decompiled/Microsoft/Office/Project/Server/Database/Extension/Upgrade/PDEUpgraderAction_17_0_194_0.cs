using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.194.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_194_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Create MSP_WEB_SECURITY_AVAILABLE_VIEWS_VIEW to optimize security checks for Views ";
}
