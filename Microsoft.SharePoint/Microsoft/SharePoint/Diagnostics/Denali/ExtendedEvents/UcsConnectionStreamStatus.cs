using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002755 RID: 10069
	internal enum UcsConnectionStreamStatus
	{
		// Token: 0x0400F78C RID: 63372
		ArbitrationLost = 15,
		// Token: 0x0400F78D RID: 63373
		Connecting = 3,
		// Token: 0x0400F78E RID: 63374
		ConnectionError = 10,
		// Token: 0x0400F78F RID: 63375
		Disconnected = 12,
		// Token: 0x0400F790 RID: 63376
		DNSLookpConnectedIP = 17,
		// Token: 0x0400F791 RID: 63377
		DnsLookupFailed = 7,
		// Token: 0x0400F792 RID: 63378
		Exception = 14,
		// Token: 0x0400F793 RID: 63379
		FlowControlled = 4,
		// Token: 0x0400F794 RID: 63380
		IdleClose = 9,
		// Token: 0x0400F795 RID: 63381
		InvalidToAddress = 8,
		// Token: 0x0400F796 RID: 63382
		LoginError = 11,
		// Token: 0x0400F797 RID: 63383
		NoMemory = 6,
		// Token: 0x0400F798 RID: 63384
		None = 0,
		// Token: 0x0400F799 RID: 63385
		NoRoute = 5,
		// Token: 0x0400F79A RID: 63386
		NumStatus = 18,
		// Token: 0x0400F79B RID: 63387
		ProtocolError = 13,
		// Token: 0x0400F79C RID: 63388
		Ready = 2,
		// Token: 0x0400F79D RID: 63389
		Shutdown = 16,
		// Token: 0x0400F79E RID: 63390
		Unavailable = 1
	}
}
