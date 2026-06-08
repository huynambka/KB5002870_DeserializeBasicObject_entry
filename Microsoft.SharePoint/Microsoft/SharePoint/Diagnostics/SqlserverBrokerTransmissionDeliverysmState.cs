using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A92 RID: 10898
	internal enum SqlserverBrokerTransmissionDeliverysmState
	{
		// Token: 0x04011282 RID: 70274
		Idle,
		// Token: 0x04011283 RID: 70275
		Sending,
		// Token: 0x04011284 RID: 70276
		SendingAck,
		// Token: 0x04011285 RID: 70277
		ResendingWaiting,
		// Token: 0x04011286 RID: 70278
		ResendingSending,
		// Token: 0x04011287 RID: 70279
		MaxState,
		// Token: 0x04011288 RID: 70280
		BadState,
		// Token: 0x04011289 RID: 70281
		NoStateChange,
		// Token: 0x0401128A RID: 70282
		Ignore
	}
}
