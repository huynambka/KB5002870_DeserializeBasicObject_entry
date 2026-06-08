using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.259.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_259_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update PUBSCHEMA.MSP_WEB_FN_SEC_PSMODE_PERM_SYNC_CaptureCategoryPermissionState to apply category denial permissions for CreateNewTaskOrAssignment";
}
