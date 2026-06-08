using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade
{
	// Token: 0x020030E2 RID: 12514
	[TargetSchemaVersion("16.0.2.1")]
	internal class FixDeleteTypeDescriptorByIdSproc : BdcDatabaseExtensionUpgradeAction
	{
		// Token: 0x17009B91 RID: 39825
		// (get) Token: 0x0601E450 RID: 123984 RVA: 0x00A787C0 File Offset: 0x00A769C0
		public override string Description
		{
			get
			{
				return "Fix proc_ar_DeleteTypeDescriptorById by removing the explicitly named primary key constraint on the used local temporary table.";
			}
		}

		// Token: 0x0601E451 RID: 123985 RVA: 0x00A787C7 File Offset: 0x00A769C7
		public override void Upgrade()
		{
			ULS.SendTraceTag(36810979U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Upgrade BCS Schema to 16.0.2.1: called FixDeleteTypeDescriptorByIdSproc.");
			base.ExecuteScriptFromResource("bcs.migration.contentdb.16_0_2_1.sql");
		}
	}
}
