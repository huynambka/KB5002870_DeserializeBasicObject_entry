using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001ED5 RID: 7893
	[Flags]
	internal enum SPShareCollectionQuerySettings
	{
		// Token: 0x0400CC1D RID: 52253
		ActiveShares = 1,
		// Token: 0x0400CC1E RID: 52254
		InactiveShares = 2,
		// Token: 0x0400CC1F RID: 52255
		DeletedShares = 4,
		// Token: 0x0400CC20 RID: 52256
		ActiveSharesOnly = 1,
		// Token: 0x0400CC21 RID: 52257
		ActiveAndInactiveShares = 3,
		// Token: 0x0400CC22 RID: 52258
		ActiveInactiveAndDeletedShares = 7
	}
}
