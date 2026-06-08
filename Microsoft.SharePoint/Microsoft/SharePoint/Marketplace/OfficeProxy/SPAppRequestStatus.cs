using System;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CE4 RID: 7396
	[Flags]
	internal enum SPAppRequestStatus
	{
		// Token: 0x0400BF4B RID: 48971
		NewRequest = 1,
		// Token: 0x0400BF4C RID: 48972
		Pending = 2,
		// Token: 0x0400BF4D RID: 48973
		Approved = 4,
		// Token: 0x0400BF4E RID: 48974
		Declined = 8,
		// Token: 0x0400BF4F RID: 48975
		Canceled = 16,
		// Token: 0x0400BF50 RID: 48976
		ApproveClosed = 32,
		// Token: 0x0400BF51 RID: 48977
		DeclineClosed = 64,
		// Token: 0x0400BF52 RID: 48978
		PendingPermission = 128
	}
}
