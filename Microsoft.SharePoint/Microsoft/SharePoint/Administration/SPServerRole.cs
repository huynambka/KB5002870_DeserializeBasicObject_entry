using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009B8 RID: 2488
	public enum SPServerRole
	{
		// Token: 0x04003D63 RID: 15715
		Invalid,
		// Token: 0x04003D64 RID: 15716
		WebFrontEnd,
		// Token: 0x04003D65 RID: 15717
		Application,
		// Token: 0x04003D66 RID: 15718
		[Obsolete("Use SPServerRole.SingleServerFarm instead.")]
		SingleServer,
		// Token: 0x04003D67 RID: 15719
		SingleServerFarm,
		// Token: 0x04003D68 RID: 15720
		DistributedCache,
		// Token: 0x04003D69 RID: 15721
		Search,
		// Token: 0x04003D6A RID: 15722
		Custom = 8,
		// Token: 0x04003D6B RID: 15723
		ApplicationWithSearch,
		// Token: 0x04003D6C RID: 15724
		WebFrontEndWithDistributedCache
	}
}
