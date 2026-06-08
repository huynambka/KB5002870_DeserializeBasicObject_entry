using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.60.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_60_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_AUTH_AuthenticateUserByAccount to read uncommitted amd MSP_UPDATE_USER_ACTIVITY to only update once a day";
}
