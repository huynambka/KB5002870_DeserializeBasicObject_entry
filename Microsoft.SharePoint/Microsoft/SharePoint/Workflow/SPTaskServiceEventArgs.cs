using System;
using System.Security.Permissions;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024D4 RID: 9428
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPTaskServiceEventArgs : ExternalDataEventArgs
	{
		// Token: 0x060170C6 RID: 94406 RVA: 0x008C97BD File Offset: 0x008C79BD
		internal SPTaskServiceEventArgs(Guid taskId, string executor, SPWorkflowTaskProperties beforeProperties, SPWorkflowTaskProperties afterProperties)
			: base(Guid.Empty, null, null)
		{
			this.taskId = taskId;
			this.executor = executor;
			this.beforeProperties = beforeProperties;
			this.afterProperties = afterProperties;
		}

		// Token: 0x060170C7 RID: 94407 RVA: 0x008C97E9 File Offset: 0x008C79E9
		internal SPTaskServiceEventArgs(Guid workflowId, IPendingWork workHandler, object workItem)
			: base(workflowId, workHandler, workItem)
		{
		}

		// Token: 0x0400EF65 RID: 61285
		public Guid taskId;

		// Token: 0x0400EF66 RID: 61286
		public string executor;

		// Token: 0x0400EF67 RID: 61287
		public SPWorkflowTaskProperties beforeProperties;

		// Token: 0x0400EF68 RID: 61288
		public SPWorkflowTaskProperties afterProperties;
	}
}
