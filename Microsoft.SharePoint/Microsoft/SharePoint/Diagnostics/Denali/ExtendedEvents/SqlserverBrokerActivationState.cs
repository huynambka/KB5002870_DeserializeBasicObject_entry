using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002738 RID: 10040
	internal enum SqlserverBrokerActivationState
	{
		// Token: 0x0400F67E RID: 63102
		Started = 1,
		// Token: 0x0400F67F RID: 63103
		Ended,
		// Token: 0x0400F680 RID: 63104
		Aborted,
		// Token: 0x0400F681 RID: 63105
		Notified,
		// Token: 0x0400F682 RID: 63106
		TaskOutput,
		// Token: 0x0400F683 RID: 63107
		FailedToStart
	}
}
