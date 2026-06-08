using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A91 RID: 10897
	internal enum SqlserverBrokerTransmissionDeliverysmEvent
	{
		// Token: 0x04011274 RID: 70260
		DialogEndpointDeleted,
		// Token: 0x04011275 RID: 70261
		EnqueuedMessages,
		// Token: 0x04011276 RID: 70262
		SendError,
		// Token: 0x04011277 RID: 70263
		ReceivedProgressiveAck,
		// Token: 0x04011278 RID: 70264
		ReceivedFullAck,
		// Token: 0x04011279 RID: 70265
		DeliveryTimerExpired,
		// Token: 0x0401127A RID: 70266
		SendMessages,
		// Token: 0x0401127B RID: 70267
		SentMessages,
		// Token: 0x0401127C RID: 70268
		SendCompletion,
		// Token: 0x0401127D RID: 70269
		NoEnqueuedMessages,
		// Token: 0x0401127E RID: 70270
		SendAck,
		// Token: 0x0401127F RID: 70271
		MaxEvent,
		// Token: 0x04011280 RID: 70272
		NoEvent
	}
}
