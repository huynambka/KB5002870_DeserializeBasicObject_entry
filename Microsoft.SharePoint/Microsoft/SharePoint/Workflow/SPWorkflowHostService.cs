using System;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024C1 RID: 9409
	internal abstract class SPWorkflowHostService
	{
		// Token: 0x17006E15 RID: 28181
		// (get) Token: 0x06016FE3 RID: 94179
		public abstract string Id { get; }

		// Token: 0x17006E16 RID: 28182
		// (get) Token: 0x06016FE4 RID: 94180
		public abstract bool IsGlobal { get; }

		// Token: 0x17006E17 RID: 28183
		// (get) Token: 0x06016FE5 RID: 94181
		public abstract bool IsReentrant { get; }

		// Token: 0x06016FE6 RID: 94182
		public abstract SPWorkflowInstance CreateInstance(SPWorkflow workflow);

		// Token: 0x06016FE7 RID: 94183
		public abstract void ReleaseInstance(Guid instanceId);

		// Token: 0x06016FE8 RID: 94184
		public abstract void TerminateInstance(Guid instanceId);

		// Token: 0x06016FE9 RID: 94185
		public abstract bool WaitUntilInstanceIdle(SPWorkflowInstance workflow, TimeSpan timeOut);

		// Token: 0x06016FEA RID: 94186
		public abstract bool DehydrateInstance(SPWorkflowInstance workflow);

		// Token: 0x06016FEB RID: 94187
		public abstract bool WaitUntilAllInstancesIdle(TimeSpan timeOut);

		// Token: 0x06016FEC RID: 94188
		public abstract bool Stop(TimeSpan timeOut);

		// Token: 0x17006E18 RID: 28184
		// (get) Token: 0x06016FED RID: 94189 RVA: 0x008C5D86 File Offset: 0x008C3F86
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}
	}
}
