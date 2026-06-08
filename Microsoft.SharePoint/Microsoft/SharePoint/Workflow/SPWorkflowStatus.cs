using System;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024FA RID: 9466
	public enum SPWorkflowStatus
	{
		// Token: 0x0400F039 RID: 61497
		NotStarted,
		// Token: 0x0400F03A RID: 61498
		FailedOnStart,
		// Token: 0x0400F03B RID: 61499
		InProgress,
		// Token: 0x0400F03C RID: 61500
		ErrorOccurred,
		// Token: 0x0400F03D RID: 61501
		StoppedByUser,
		// Token: 0x0400F03E RID: 61502
		Completed,
		// Token: 0x0400F03F RID: 61503
		FailedOnStartRetrying,
		// Token: 0x0400F040 RID: 61504
		ErrorOccurredRetrying,
		// Token: 0x0400F041 RID: 61505
		ViewQueryOverflow,
		// Token: 0x0400F042 RID: 61506
		Max = 15
	}
}
