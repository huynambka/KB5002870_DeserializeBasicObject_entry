using System;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A21 RID: 6689
	[Flags]
	internal enum SPDistributedCacheConfigurationStep
	{
		// Token: 0x0400AC7C RID: 44156
		None = 0,
		// Token: 0x0400AC7D RID: 44157
		RegisterCacheHost = 1,
		// Token: 0x0400AC7E RID: 44158
		AddCacheHost = 2,
		// Token: 0x0400AC7F RID: 44159
		AddCacheAdmin = 4
	}
}
