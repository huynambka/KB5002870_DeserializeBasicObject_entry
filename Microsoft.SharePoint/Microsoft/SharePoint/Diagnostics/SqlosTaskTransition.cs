using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AC0 RID: 10944
	internal enum SqlosTaskTransition
	{
		// Token: 0x0401168C RID: 71308
		Resuming,
		// Token: 0x0401168D RID: 71309
		InstantResuming,
		// Token: 0x0401168E RID: 71310
		Suspending,
		// Token: 0x0401168F RID: 71311
		SwitchToPreemptive,
		// Token: 0x04011690 RID: 71312
		SwitchToNonPreemptive,
		// Token: 0x04011691 RID: 71313
		Attach,
		// Token: 0x04011692 RID: 71314
		Detach
	}
}
