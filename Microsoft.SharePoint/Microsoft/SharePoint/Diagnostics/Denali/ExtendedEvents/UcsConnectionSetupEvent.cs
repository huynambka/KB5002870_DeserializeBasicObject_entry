using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002753 RID: 10067
	internal enum UcsConnectionSetupEvent
	{
		// Token: 0x0400F770 RID: 63344
		Accepted = 6,
		// Token: 0x0400F771 RID: 63345
		AsyncConnect = 1,
		// Token: 0x0400F772 RID: 63346
		Closed = 8,
		// Token: 0x0400F773 RID: 63347
		Closing = 7,
		// Token: 0x0400F774 RID: 63348
		Connected = 5,
		// Token: 0x0400F775 RID: 63349
		ConnectFailed = 4,
		// Token: 0x0400F776 RID: 63350
		Connecting = 3,
		// Token: 0x0400F777 RID: 63351
		ConnectRequest = 0,
		// Token: 0x0400F778 RID: 63352
		DnsLookup = 2,
		// Token: 0x0400F779 RID: 63353
		RecvError = 9,
		// Token: 0x0400F77A RID: 63354
		SendError
	}
}
