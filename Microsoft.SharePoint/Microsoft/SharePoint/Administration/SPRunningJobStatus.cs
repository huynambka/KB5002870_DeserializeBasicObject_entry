using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009AB RID: 2475
	public enum SPRunningJobStatus
	{
		// Token: 0x04003D01 RID: 15617
		Scheduled,
		// Token: 0x04003D02 RID: 15618
		Initialized,
		// Token: 0x04003D03 RID: 15619
		Succeeded,
		// Token: 0x04003D04 RID: 15620
		Failed,
		// Token: 0x04003D05 RID: 15621
		Retry,
		// Token: 0x04003D06 RID: 15622
		Aborted,
		// Token: 0x04003D07 RID: 15623
		Pausing,
		// Token: 0x04003D08 RID: 15624
		Paused
	}
}
