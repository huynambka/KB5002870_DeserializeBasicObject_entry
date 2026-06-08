using System;
using System.Security.Permissions;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024CA RID: 9418
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPActivationEventArgs : ExternalDataEventArgs
	{
		// Token: 0x0601708F RID: 94351 RVA: 0x008C9311 File Offset: 0x008C7511
		internal SPActivationEventArgs(Guid workflowId, SPWorkflowActivationProperties properties)
			: base(workflowId, null, null)
		{
			this.workflowId = workflowId;
			this.properties = properties;
		}

		// Token: 0x06017090 RID: 94352 RVA: 0x008C932A File Offset: 0x008C752A
		internal SPActivationEventArgs(Guid workflowId, IPendingWork workHandler, object workItem)
			: base(workflowId, workHandler, workItem)
		{
		}

		// Token: 0x0400EF53 RID: 61267
		public Guid workflowId;

		// Token: 0x0400EF54 RID: 61268
		public SPWorkflowActivationProperties properties;
	}
}
