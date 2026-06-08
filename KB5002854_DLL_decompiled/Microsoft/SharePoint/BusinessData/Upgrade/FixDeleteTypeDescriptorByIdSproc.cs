using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade;

[TargetSchemaVersion("16.0.2.1")]
internal class FixDeleteTypeDescriptorByIdSproc : BdcDatabaseExtensionUpgradeAction
{
	public override string Description => "Fix proc_ar_DeleteTypeDescriptorById by removing the explicitly named primary key constraint on the used local temporary table.";

	public override void Upgrade()
	{
		ULS.SendTraceTag(36810979u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Upgrade BCS Schema to 16.0.2.1: called FixDeleteTypeDescriptorByIdSproc.");
		ExecuteScriptFromResource("bcs.migration.contentdb.16_0_2_1.sql");
	}
}
