using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A8B RID: 10891
	internal enum SqlserverBrokerTaskIdempotentState
	{
		// Token: 0x04011235 RID: 70197
		xNotInit,
		// Token: 0x04011236 RID: 70198
		NotScheduled,
		// Token: 0x04011237 RID: 70199
		Scheduled,
		// Token: 0x04011238 RID: 70200
		Running,
		// Token: 0x04011239 RID: 70201
		RunningAndReScheduled
	}
}
