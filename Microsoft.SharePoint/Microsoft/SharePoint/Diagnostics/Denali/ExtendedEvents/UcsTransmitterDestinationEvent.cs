using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002812 RID: 10258
	internal enum UcsTransmitterDestinationEvent
	{
		// Token: 0x04010182 RID: 65922
		Subscribe,
		// Token: 0x04010183 RID: 65923
		Unsubscribe,
		// Token: 0x04010184 RID: 65924
		Process,
		// Token: 0x04010185 RID: 65925
		Processed,
		// Token: 0x04010186 RID: 65926
		Unsuppress,
		// Token: 0x04010187 RID: 65927
		TransportReady,
		// Token: 0x04010188 RID: 65928
		TransportFlowControl,
		// Token: 0x04010189 RID: 65929
		TransportDisconnect
	}
}
