using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A8F RID: 10895
	internal enum SqlserverBrokerTransmissionAcksmState
	{
		// Token: 0x04011259 RID: 70233
		Idle,
		// Token: 0x0401125A RID: 70234
		AckTimerSet,
		// Token: 0x0401125B RID: 70235
		AckPending,
		// Token: 0x0401125C RID: 70236
		AckAlways,
		// Token: 0x0401125D RID: 70237
		AckAlwaysAckPending,
		// Token: 0x0401125E RID: 70238
		MaxState,
		// Token: 0x0401125F RID: 70239
		BadState,
		// Token: 0x04011260 RID: 70240
		NoStateChange,
		// Token: 0x04011261 RID: 70241
		Ignore
	}
}
