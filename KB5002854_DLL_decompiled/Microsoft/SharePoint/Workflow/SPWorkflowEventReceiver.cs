using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPWorkflowEventReceiver : SPEventReceiverBase, ISPWorkflowEventReceiver
{
	public virtual void WorkflowStarting(SPWorkflowEventProperties properties)
	{
		properties.Status = SPEventReceiverStatus.Continue;
	}

	public virtual void WorkflowStarted(SPWorkflowEventProperties properties)
	{
		properties.Status = SPEventReceiverStatus.Continue;
	}

	public virtual void WorkflowPostponed(SPWorkflowEventProperties properties)
	{
		properties.Status = SPEventReceiverStatus.Continue;
	}

	public virtual void WorkflowCompleted(SPWorkflowEventProperties properties)
	{
		properties.Status = SPEventReceiverStatus.Continue;
	}
}
