using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027AE RID: 10158
	internal enum SqlserverHadrThreadPoolTaskState
	{
		// Token: 0x0400FA7C RID: 64124
		Aborted = 7,
		// Token: 0x0400FA7D RID: 64125
		Completed,
		// Token: 0x0400FA7E RID: 64126
		Created = 0,
		// Token: 0x0400FA7F RID: 64127
		Executing = 6,
		// Token: 0x0400FA80 RID: 64128
		Initialized = 1,
		// Token: 0x0400FA81 RID: 64129
		OnDispatcherQueue = 4,
		// Token: 0x0400FA82 RID: 64130
		OnRedundantQueue,
		// Token: 0x0400FA83 RID: 64131
		OnResourceQueue = 3,
		// Token: 0x0400FA84 RID: 64132
		OnTimerQueue = 2
	}
}
