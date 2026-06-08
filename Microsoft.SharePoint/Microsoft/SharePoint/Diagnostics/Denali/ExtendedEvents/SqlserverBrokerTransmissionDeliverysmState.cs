using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002745 RID: 10053
	internal enum SqlserverBrokerTransmissionDeliverysmState
	{
		// Token: 0x0400F6E3 RID: 63203
		BadState = 6,
		// Token: 0x0400F6E4 RID: 63204
		Idle = 0,
		// Token: 0x0400F6E5 RID: 63205
		Ignore = 8,
		// Token: 0x0400F6E6 RID: 63206
		MaxState = 5,
		// Token: 0x0400F6E7 RID: 63207
		NoStateChange = 7,
		// Token: 0x0400F6E8 RID: 63208
		ResendingSending = 4,
		// Token: 0x0400F6E9 RID: 63209
		ResendingWaiting = 3,
		// Token: 0x0400F6EA RID: 63210
		Sending = 1,
		// Token: 0x0400F6EB RID: 63211
		SendingAck
	}
}
