using System;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002500 RID: 9472
	[Flags]
	internal enum SPWorkflowRunOptionsInternal
	{
		// Token: 0x0400F051 RID: 61521
		Synchronous = 1,
		// Token: 0x0400F052 RID: 61522
		AllowThrottle = 2,
		// Token: 0x0400F053 RID: 61523
		Asynchronous = 4,
		// Token: 0x0400F054 RID: 61524
		IsStarting = 256,
		// Token: 0x0400F055 RID: 61525
		ProcessNewEvents = 512,
		// Token: 0x0400F056 RID: 61526
		ProcessNoEvents = 1024,
		// Token: 0x0400F057 RID: 61527
		CreateOnlyDefault = 1030
	}
}
