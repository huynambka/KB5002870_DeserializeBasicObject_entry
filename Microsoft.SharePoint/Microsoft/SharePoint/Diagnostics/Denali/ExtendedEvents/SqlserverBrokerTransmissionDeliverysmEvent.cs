using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002744 RID: 10052
	internal enum SqlserverBrokerTransmissionDeliverysmEvent
	{
		// Token: 0x0400F6D5 RID: 63189
		DeliveryTimerExpired = 5,
		// Token: 0x0400F6D6 RID: 63190
		DialogEndpointDeleted = 0,
		// Token: 0x0400F6D7 RID: 63191
		EnqueuedMessages,
		// Token: 0x0400F6D8 RID: 63192
		MaxEvent = 11,
		// Token: 0x0400F6D9 RID: 63193
		NoEnqueuedMessages = 9,
		// Token: 0x0400F6DA RID: 63194
		NoEvent = 12,
		// Token: 0x0400F6DB RID: 63195
		ReceivedFullAck = 4,
		// Token: 0x0400F6DC RID: 63196
		ReceivedProgressiveAck = 3,
		// Token: 0x0400F6DD RID: 63197
		SendAck = 10,
		// Token: 0x0400F6DE RID: 63198
		SendCompletion = 8,
		// Token: 0x0400F6DF RID: 63199
		SendError = 2,
		// Token: 0x0400F6E0 RID: 63200
		SendMessages = 6,
		// Token: 0x0400F6E1 RID: 63201
		SentMessages
	}
}
