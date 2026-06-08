using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024B4 RID: 9396
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPWorkflowEventReceiver : SPEventReceiverBase, ISPWorkflowEventReceiver
	{
		// Token: 0x06016F42 RID: 94018 RVA: 0x008C029E File Offset: 0x008BE49E
		public virtual void WorkflowStarting(SPWorkflowEventProperties properties)
		{
			properties.Status = SPEventReceiverStatus.Continue;
		}

		// Token: 0x06016F43 RID: 94019 RVA: 0x008C02A7 File Offset: 0x008BE4A7
		public virtual void WorkflowStarted(SPWorkflowEventProperties properties)
		{
			properties.Status = SPEventReceiverStatus.Continue;
		}

		// Token: 0x06016F44 RID: 94020 RVA: 0x008C02B0 File Offset: 0x008BE4B0
		public virtual void WorkflowPostponed(SPWorkflowEventProperties properties)
		{
			properties.Status = SPEventReceiverStatus.Continue;
		}

		// Token: 0x06016F45 RID: 94021 RVA: 0x008C02B9 File Offset: 0x008BE4B9
		public virtual void WorkflowCompleted(SPWorkflowEventProperties properties)
		{
			properties.Status = SPEventReceiverStatus.Continue;
		}
	}
}
