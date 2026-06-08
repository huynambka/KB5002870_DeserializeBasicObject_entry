using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade;

[TargetSchemaVersion("16.0.3.0")]
internal class GrantExecutePermissionOnDeleteTypeDescriptorByIdSproc : BdcDatabaseExtensionUpgradeAction
{
	public override string Description => "Grant execute permission on the proc_ar_DeleteTypeDescriptorById procedure to the SPDataAccess role.";

	public override void Upgrade()
	{
		ULS.SendTraceTag(37298762u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Upgrade BCS Schema to 16.0.3.0: called GrantExecutePermissionOnDeleteTypeDescriptorByIdSproc.");
		ExecuteScriptFromResource("bcs.migration.contentdb.16_0_3_0.sql");
	}
}
