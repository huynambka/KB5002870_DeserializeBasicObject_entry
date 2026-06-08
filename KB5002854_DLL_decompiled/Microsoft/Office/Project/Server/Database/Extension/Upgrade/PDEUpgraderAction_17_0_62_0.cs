using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.62.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_62_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add sproc MSP_AUTH_AuthenticateUserByAccountWithNoUpdate to stop updating Last Connect date for resources";
}
