using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024FF RID: 9471
	[SubsetCallableType]
	public enum SPWorkflowRunOptions
	{
		// Token: 0x0400F04D RID: 61517
		Synchronous = 1,
		// Token: 0x0400F04E RID: 61518
		SynchronousAllowPostpone = 3,
		// Token: 0x0400F04F RID: 61519
		Asynchronous = 6
	}
}
