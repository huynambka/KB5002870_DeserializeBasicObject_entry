using System;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A1D RID: 6685
	[Flags]
	public enum SPDistributedItemsContainerAttributes
	{
		// Token: 0x0400AC53 RID: 44115
		Default = 0,
		// Token: 0x0400AC54 RID: 44116
		HAEnabled = 1,
		// Token: 0x0400AC55 RID: 44117
		LocalCacheEnabled = 2,
		// Token: 0x0400AC56 RID: 44118
		NotificationsEnabled = 4,
		// Token: 0x0400AC57 RID: 44119
		NoEviction = 8
	}
}
