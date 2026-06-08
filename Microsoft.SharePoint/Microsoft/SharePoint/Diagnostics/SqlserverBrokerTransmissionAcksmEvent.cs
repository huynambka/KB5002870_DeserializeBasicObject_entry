using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A8E RID: 10894
	internal enum SqlserverBrokerTransmissionAcksmEvent
	{
		// Token: 0x04011250 RID: 70224
		AckTimerExpired,
		// Token: 0x04011251 RID: 70225
		ReceivedNewMessages,
		// Token: 0x04011252 RID: 70226
		SentMessages,
		// Token: 0x04011253 RID: 70227
		SubmitAckIfNeeded,
		// Token: 0x04011254 RID: 70228
		TooManyUnacknowledgedMessages,
		// Token: 0x04011255 RID: 70229
		Reset,
		// Token: 0x04011256 RID: 70230
		MaxEvent,
		// Token: 0x04011257 RID: 70231
		NoEvent
	}
}
