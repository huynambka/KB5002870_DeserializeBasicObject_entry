using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.25.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_25_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_WEB_FN_SEC_PSMODE_PERM_SYNC_CaptureGlobalPermissionState";
}
