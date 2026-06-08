using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024B0 RID: 9392
	[SubsetCallableType]
	public enum SPWorkflowEventCompletionType
	{
		// Token: 0x0400EECD RID: 61133
		NotApplicable = -1,
		// Token: 0x0400EECE RID: 61134
		Completed,
		// Token: 0x0400EECF RID: 61135
		FailedOnStart,
		// Token: 0x0400EED0 RID: 61136
		Errored,
		// Token: 0x0400EED1 RID: 61137
		ExternallyTerminated,
		// Token: 0x0400EED2 RID: 61138
		InternallyTerminated
	}
}
