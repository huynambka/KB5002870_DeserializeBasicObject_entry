using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.61.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_61_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Change MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_DeleteAllOldPermissionStates to also delete sync states where CREATED_DATE is not set";
}
