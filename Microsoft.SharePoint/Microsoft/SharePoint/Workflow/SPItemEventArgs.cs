using System;
using System.Collections;
using System.Security.Permissions;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024CB RID: 9419
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPItemEventArgs : ExternalDataEventArgs
	{
		// Token: 0x06017091 RID: 94353 RVA: 0x008C9335 File Offset: 0x008C7535
		internal SPItemEventArgs(Guid workflowId, Hashtable beforeProperties, Hashtable afterProperties)
			: base(workflowId, null, null)
		{
			this.workflowId = workflowId;
			this.beforeProperties = beforeProperties;
			this.afterProperties = afterProperties;
		}

		// Token: 0x06017092 RID: 94354 RVA: 0x008C9355 File Offset: 0x008C7555
		internal SPItemEventArgs(Guid workflowId, IPendingWork workHandler, object workItem)
			: base(workflowId, workHandler, workItem)
		{
		}

		// Token: 0x0400EF55 RID: 61269
		public Guid workflowId;

		// Token: 0x0400EF56 RID: 61270
		public Hashtable beforeProperties;

		// Token: 0x0400EF57 RID: 61271
		public Hashtable afterProperties;
	}
}
