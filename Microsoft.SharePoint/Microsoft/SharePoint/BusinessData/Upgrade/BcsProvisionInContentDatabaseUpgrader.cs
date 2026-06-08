using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade
{
	// Token: 0x020030E0 RID: 12512
	[TargetSchemaVersion("16.0.1.0")]
	internal class BcsProvisionInContentDatabaseUpgrader : BdcDatabaseExtensionUpgradeAction
	{
		// Token: 0x17009B8F RID: 39823
		// (get) Token: 0x0601E44A RID: 123978 RVA: 0x00A78734 File Offset: 0x00A76934
		public override string Description
		{
			get
			{
				return "Create the BDC related schema in Content Database.";
			}
		}

		// Token: 0x0601E44B RID: 123979 RVA: 0x00A7873C File Offset: 0x00A7693C
		public override void Upgrade()
		{
			ULS.SendTraceTag(5571010U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Create BCS schema");
			SPContentDatabase spcontentDatabase = base.UpgradableObject as SPContentDatabase;
			BdcDatabaseExtension bdcDatabaseExtension = new BdcDatabaseExtension();
			bdcDatabaseExtension.ProvisionLatestSchema(spcontentDatabase);
		}
	}
}
