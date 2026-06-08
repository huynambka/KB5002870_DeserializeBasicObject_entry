using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.254.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_254_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Edit Wss export sproc to also export newly added field OwnerClaimsAccount";
}
