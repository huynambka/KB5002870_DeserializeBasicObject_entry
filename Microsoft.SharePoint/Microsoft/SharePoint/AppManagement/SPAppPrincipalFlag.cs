using System;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x02003890 RID: 14480
	[Flags]
	internal enum SPAppPrincipalFlag
	{
		// Token: 0x0401B053 RID: 110675
		None = 0,
		// Token: 0x0401B054 RID: 110676
		Killed = 1,
		// Token: 0x0401B055 RID: 110677
		SiteOnly = 2,
		// Token: 0x0401B056 RID: 110678
		AllowAppOnlyPolicy = 4,
		// Token: 0x0401B057 RID: 110679
		Deleted = 8,
		// Token: 0x0401B058 RID: 110680
		AutoDeployed = 16,
		// Token: 0x0401B059 RID: 110681
		IsInternalDirectoryOnlyApp = 32,
		// Token: 0x0401B05A RID: 110682
		LinkedToDevTenant = 64
	}
}
