using System;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024EC RID: 9452
	[NoNameChangeOnRemoteAuthoring]
	public enum SPWorkflowHistoryEventType
	{
		// Token: 0x0400EFC7 RID: 61383
		None,
		// Token: 0x0400EFC8 RID: 61384
		WorkflowStarted,
		// Token: 0x0400EFC9 RID: 61385
		WorkflowCompleted,
		// Token: 0x0400EFCA RID: 61386
		WorkflowCancelled,
		// Token: 0x0400EFCB RID: 61387
		WorkflowDeleted,
		// Token: 0x0400EFCC RID: 61388
		TaskCreated,
		// Token: 0x0400EFCD RID: 61389
		TaskCompleted,
		// Token: 0x0400EFCE RID: 61390
		TaskModified,
		// Token: 0x0400EFCF RID: 61391
		TaskRolledBack,
		// Token: 0x0400EFD0 RID: 61392
		TaskDeleted,
		// Token: 0x0400EFD1 RID: 61393
		WorkflowError,
		// Token: 0x0400EFD2 RID: 61394
		WorkflowComment
	}
}
