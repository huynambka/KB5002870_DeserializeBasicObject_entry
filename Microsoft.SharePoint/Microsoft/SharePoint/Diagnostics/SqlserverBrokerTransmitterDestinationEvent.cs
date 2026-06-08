using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A96 RID: 10902
	internal enum SqlserverBrokerTransmitterDestinationEvent
	{
		// Token: 0x0401129C RID: 70300
		Subscribe,
		// Token: 0x0401129D RID: 70301
		Unsubscribe,
		// Token: 0x0401129E RID: 70302
		Process,
		// Token: 0x0401129F RID: 70303
		Processed,
		// Token: 0x040112A0 RID: 70304
		Unsuppress,
		// Token: 0x040112A1 RID: 70305
		TransportReady,
		// Token: 0x040112A2 RID: 70306
		TransportFlowControl,
		// Token: 0x040112A3 RID: 70307
		TransportDisconnect
	}
}
