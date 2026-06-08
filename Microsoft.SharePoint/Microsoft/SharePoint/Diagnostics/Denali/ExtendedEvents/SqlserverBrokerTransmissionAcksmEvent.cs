using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002741 RID: 10049
	internal enum SqlserverBrokerTransmissionAcksmEvent
	{
		// Token: 0x0400F6B1 RID: 63153
		AckTimerExpired,
		// Token: 0x0400F6B2 RID: 63154
		ReceivedNewMessages,
		// Token: 0x0400F6B3 RID: 63155
		SentMessages,
		// Token: 0x0400F6B4 RID: 63156
		SubmitAckIfNeeded,
		// Token: 0x0400F6B5 RID: 63157
		TooManyUnacknowledgedMessages,
		// Token: 0x0400F6B6 RID: 63158
		Reset,
		// Token: 0x0400F6B7 RID: 63159
		MaxEvent,
		// Token: 0x0400F6B8 RID: 63160
		NoEvent
	}
}
