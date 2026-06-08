using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.11.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_11_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Tweak the MSP_WEB_FN_SEC_PSMODE_PERM_SYNC_GetCategoryRelationsForAllUsersOnProjectSiteSyncPermissions_NONCLAIMSCOMPLIANT a bit to fix some deadlocks";
}
