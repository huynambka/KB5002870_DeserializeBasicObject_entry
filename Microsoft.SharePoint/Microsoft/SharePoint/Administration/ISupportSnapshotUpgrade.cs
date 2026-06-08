using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000654 RID: 1620
	internal interface ISupportSnapshotUpgrade
	{
		// Token: 0x06003FF9 RID: 16377
		void CreateUpgradeSnapshot();

		// Token: 0x06003FFA RID: 16378
		void DrainConnections();

		// Token: 0x06003FFB RID: 16379
		void CreateUpgradeSnapshotAndDrainConnections();

		// Token: 0x06003FFC RID: 16380
		void RevertFromUpgradeSnapshot();

		// Token: 0x06003FFD RID: 16381
		void DeleteUpgradeSnapshot();

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x06003FFE RID: 16382
		// (set) Token: 0x06003FFF RID: 16383
		bool SupportsSnapshotUpgrade { get; set; }
	}
}
