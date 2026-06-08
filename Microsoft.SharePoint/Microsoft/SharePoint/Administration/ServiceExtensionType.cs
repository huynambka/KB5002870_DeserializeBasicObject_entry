using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009C3 RID: 2499
	public enum ServiceExtensionType
	{
		// Token: 0x04003D83 RID: 15747
		DefaultDatabase = 1,
		// Token: 0x04003D84 RID: 15748
		Project,
		// Token: 0x04003D85 RID: 15749
		UserProfile = 4,
		// Token: 0x04003D86 RID: 15750
		SiteSubscription = 8,
		// Token: 0x04003D87 RID: 15751
		BDC = 16,
		// Token: 0x04003D88 RID: 15752
		Securityobjects = 32,
		// Token: 0x04003D89 RID: 15753
		Taxonomy = 64,
		// Token: 0x04003D8A RID: 15754
		AppManagement = 128,
		// Token: 0x04003D8B RID: 15755
		SPSearch = 256,
		// Token: 0x04003D8C RID: 15756
		All = 2147483647
	}
}
