using System;
using System.Security.Permissions;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPTaskServiceEventArgs : ExternalDataEventArgs
{
	public Guid taskId;

	public string executor;

	public SPWorkflowTaskProperties beforeProperties;

	public SPWorkflowTaskProperties afterProperties;

	internal SPTaskServiceEventArgs(Guid taskId, string executor, SPWorkflowTaskProperties beforeProperties, SPWorkflowTaskProperties afterProperties)
		: base(Guid.Empty, null, null)
	{
		this.taskId = taskId;
		this.executor = executor;
		this.beforeProperties = beforeProperties;
		this.afterProperties = afterProperties;
	}

	internal SPTaskServiceEventArgs(Guid workflowId, IPendingWork workHandler, object workItem)
		: base(workflowId, workHandler, workItem)
	{
	}
}
