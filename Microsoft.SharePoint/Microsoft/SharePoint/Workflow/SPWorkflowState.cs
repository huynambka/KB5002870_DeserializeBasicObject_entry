using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024F8 RID: 9464
	[Flags]
	[SubsetCallableType]
	public enum SPWorkflowState
	{
		// Token: 0x0400F028 RID: 61480
		None = 0,
		// Token: 0x0400F029 RID: 61481
		Locked = 1,
		// Token: 0x0400F02A RID: 61482
		Running = 2,
		// Token: 0x0400F02B RID: 61483
		Completed = 4,
		// Token: 0x0400F02C RID: 61484
		Cancelled = 8,
		// Token: 0x0400F02D RID: 61485
		Expiring = 16,
		// Token: 0x0400F02E RID: 61486
		Expired = 32,
		// Token: 0x0400F02F RID: 61487
		Faulting = 64,
		// Token: 0x0400F030 RID: 61488
		Terminated = 128,
		// Token: 0x0400F031 RID: 61489
		Suspended = 256,
		// Token: 0x0400F032 RID: 61490
		Orphaned = 512,
		// Token: 0x0400F033 RID: 61491
		HasNewEvents = 1024,
		// Token: 0x0400F034 RID: 61492
		NotStarted = 2048,
		// Token: 0x0400F035 RID: 61493
		All = 4095
	}
}
