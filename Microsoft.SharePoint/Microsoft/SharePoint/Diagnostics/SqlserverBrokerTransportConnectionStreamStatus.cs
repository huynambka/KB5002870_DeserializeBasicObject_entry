using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A9F RID: 10911
	internal enum SqlserverBrokerTransportConnectionStreamStatus
	{
		// Token: 0x04011313 RID: 70419
		None,
		// Token: 0x04011314 RID: 70420
		Unavailable,
		// Token: 0x04011315 RID: 70421
		Ready,
		// Token: 0x04011316 RID: 70422
		Connecting,
		// Token: 0x04011317 RID: 70423
		FlowControlled,
		// Token: 0x04011318 RID: 70424
		NoRoute,
		// Token: 0x04011319 RID: 70425
		NoMemory,
		// Token: 0x0401131A RID: 70426
		DnsLookupFailed,
		// Token: 0x0401131B RID: 70427
		InvalidToAddress,
		// Token: 0x0401131C RID: 70428
		IdleClose,
		// Token: 0x0401131D RID: 70429
		ConnectionError,
		// Token: 0x0401131E RID: 70430
		LoginError,
		// Token: 0x0401131F RID: 70431
		Disconnected,
		// Token: 0x04011320 RID: 70432
		ProtocolError,
		// Token: 0x04011321 RID: 70433
		Exception,
		// Token: 0x04011322 RID: 70434
		ArbitrationLost,
		// Token: 0x04011323 RID: 70435
		Shutdown,
		// Token: 0x04011324 RID: 70436
		DNSLookpConnectedIP,
		// Token: 0x04011325 RID: 70437
		NumStatus
	}
}
