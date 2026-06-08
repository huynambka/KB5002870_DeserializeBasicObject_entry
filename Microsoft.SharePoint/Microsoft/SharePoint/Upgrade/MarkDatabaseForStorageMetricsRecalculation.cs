using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031B6 RID: 12726
	[TargetSchemaVersion("16.0.4.0")]
	internal class MarkDatabaseForStorageMetricsRecalculation : SPContentDatabaseAction2
	{
		// Token: 0x17009D21 RID: 40225
		// (get) Token: 0x0601E6C8 RID: 124616 RVA: 0x00A7A690 File Offset: 0x00A78890
		public override string Description
		{
			get
			{
				return "Marks database for storage metrics recalculation";
			}
		}

		// Token: 0x0601E6C9 RID: 124617 RVA: 0x00A7A698 File Offset: 0x00A78898
		public override void Upgrade()
		{
			SPContentDatabase spcontentDatabase = base.UpgradableObject as SPContentDatabase;
			spcontentDatabase.SetDatabaseInformation("StorageMetricsJobLastProcessedTime", "0");
		}
	}
}
