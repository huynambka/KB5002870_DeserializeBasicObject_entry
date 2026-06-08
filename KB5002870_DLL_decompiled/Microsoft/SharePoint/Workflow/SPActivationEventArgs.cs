using System;
using System.Security.Permissions;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPActivationEventArgs : ExternalDataEventArgs
{
	public Guid workflowId;

	public SPWorkflowActivationProperties properties;

	internal SPActivationEventArgs(Guid workflowId, SPWorkflowActivationProperties properties)
		: base(workflowId, null, null)
	{
		this.workflowId = workflowId;
		this.properties = properties;
	}

	internal SPActivationEventArgs(Guid workflowId, IPendingWork workHandler, object workItem)
		: base(workflowId, workHandler, workItem)
	{
	}
}
