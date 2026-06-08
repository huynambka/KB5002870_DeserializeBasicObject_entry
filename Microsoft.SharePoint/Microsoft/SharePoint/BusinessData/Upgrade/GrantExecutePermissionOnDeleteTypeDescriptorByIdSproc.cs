using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade
{
	// Token: 0x020030E3 RID: 12515
	[TargetSchemaVersion("16.0.3.0")]
	internal class GrantExecutePermissionOnDeleteTypeDescriptorByIdSproc : BdcDatabaseExtensionUpgradeAction
	{
		// Token: 0x17009B92 RID: 39826
		// (get) Token: 0x0601E453 RID: 123987 RVA: 0x00A787F2 File Offset: 0x00A769F2
		public override string Description
		{
			get
			{
				return "Grant execute permission on the proc_ar_DeleteTypeDescriptorById procedure to the SPDataAccess role.";
			}
		}

		// Token: 0x0601E454 RID: 123988 RVA: 0x00A787F9 File Offset: 0x00A769F9
		public override void Upgrade()
		{
			ULS.SendTraceTag(37298762U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Upgrade BCS Schema to 16.0.3.0: called GrantExecutePermissionOnDeleteTypeDescriptorByIdSproc.");
			base.ExecuteScriptFromResource("bcs.migration.contentdb.16_0_3_0.sql");
		}
	}
}
