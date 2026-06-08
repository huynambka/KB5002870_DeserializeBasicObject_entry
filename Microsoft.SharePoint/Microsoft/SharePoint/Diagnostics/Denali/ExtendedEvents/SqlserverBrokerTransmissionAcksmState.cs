using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002742 RID: 10050
	internal enum SqlserverBrokerTransmissionAcksmState
	{
		// Token: 0x0400F6BA RID: 63162
		Idle,
		// Token: 0x0400F6BB RID: 63163
		AckTimerSet,
		// Token: 0x0400F6BC RID: 63164
		AckPending,
		// Token: 0x0400F6BD RID: 63165
		AckAlways,
		// Token: 0x0400F6BE RID: 63166
		AckAlwaysAckPending,
		// Token: 0x0400F6BF RID: 63167
		MaxState,
		// Token: 0x0400F6C0 RID: 63168
		BadState,
		// Token: 0x0400F6C1 RID: 63169
		NoStateChange,
		// Token: 0x0400F6C2 RID: 63170
		Ignore
	}
}
