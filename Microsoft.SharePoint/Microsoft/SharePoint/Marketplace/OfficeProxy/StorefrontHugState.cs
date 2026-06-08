using System;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CE3 RID: 7395
	internal enum StorefrontHugState
	{
		// Token: 0x0400BF44 RID: 48964
		None = -1,
		// Token: 0x0400BF45 RID: 48965
		Success,
		// Token: 0x0400BF46 RID: 48966
		Wait,
		// Token: 0x0400BF47 RID: 48967
		Retry,
		// Token: 0x0400BF48 RID: 48968
		Failed,
		// Token: 0x0400BF49 RID: 48969
		ShowConfirm
	}
}
