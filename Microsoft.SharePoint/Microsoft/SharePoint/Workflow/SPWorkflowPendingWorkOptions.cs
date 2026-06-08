using System;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024E8 RID: 9448
	[Flags]
	internal enum SPWorkflowPendingWorkOptions
	{
		// Token: 0x0400EFB9 RID: 61369
		None = 0,
		// Token: 0x0400EFBA RID: 61370
		RequireTransactionScope = 1,
		// Token: 0x0400EFBB RID: 61371
		BeginNoTransactionScope = 2
	}
}
