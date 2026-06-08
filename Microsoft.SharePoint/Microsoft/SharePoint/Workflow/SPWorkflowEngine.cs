using System;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024C4 RID: 9412
	internal abstract class SPWorkflowEngine
	{
		// Token: 0x17006E2D RID: 28205
		// (get) Token: 0x06017029 RID: 94249
		public abstract string Id { get; }

		// Token: 0x17006E2E RID: 28206
		// (get) Token: 0x0601702A RID: 94250
		public abstract bool IsGlobal { get; }

		// Token: 0x17006E2F RID: 28207
		// (get) Token: 0x0601702B RID: 94251
		public abstract bool IsReentrant { get; }

		// Token: 0x0601702C RID: 94252
		internal abstract bool RunWorkflow(SPWorkflowHostService host, SPWorkflow workflow, Collection<SPWorkflowEvent> events, TimeSpan timeOut);

		// Token: 0x0601702D RID: 94253
		internal abstract SPWorkflow CreateWorkflow(object context, SPWorkflowAssociation assoc, SPWorkflowEvent startEvent, bool bCreateOnly);
	}
}
