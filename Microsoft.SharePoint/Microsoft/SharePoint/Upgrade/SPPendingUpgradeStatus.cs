using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003089 RID: 12425
	public enum SPPendingUpgradeStatus
	{
		// Token: 0x040191B4 RID: 102836
		Unknown = -1,
		// Token: 0x040191B5 RID: 102837
		OK,
		// Token: 0x040191B6 RID: 102838
		NeedsUpgradeBackwardsCompatible,
		// Token: 0x040191B7 RID: 102839
		NeedsUpgrade,
		// Token: 0x040191B8 RID: 102840
		CannotUpgrade
	}
}
