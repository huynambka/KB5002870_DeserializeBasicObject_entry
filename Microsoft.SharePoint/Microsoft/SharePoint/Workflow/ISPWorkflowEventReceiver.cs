using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024B3 RID: 9395
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISPWorkflowEventReceiver
	{
		// Token: 0x06016F3E RID: 94014
		void WorkflowStarting(SPWorkflowEventProperties properties);

		// Token: 0x06016F3F RID: 94015
		void WorkflowStarted(SPWorkflowEventProperties properties);

		// Token: 0x06016F40 RID: 94016
		void WorkflowPostponed(SPWorkflowEventProperties properties);

		// Token: 0x06016F41 RID: 94017
		void WorkflowCompleted(SPWorkflowEventProperties properties);
	}
}
