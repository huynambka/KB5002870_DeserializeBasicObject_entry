using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200280A RID: 10250
	internal enum UcsTaskIdempotentState
	{
		// Token: 0x0401014B RID: 65867
		NotScheduled = 1,
		// Token: 0x0401014C RID: 65868
		Running = 3,
		// Token: 0x0401014D RID: 65869
		RunningAndReScheduled,
		// Token: 0x0401014E RID: 65870
		Scheduled = 2,
		// Token: 0x0401014F RID: 65871
		xNotInit = 0
	}
}
