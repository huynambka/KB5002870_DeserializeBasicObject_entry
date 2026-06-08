using System;
using System.Collections;
using System.Security.Permissions;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPItemEventArgs : ExternalDataEventArgs
{
	public Guid workflowId;

	public Hashtable beforeProperties;

	public Hashtable afterProperties;

	internal SPItemEventArgs(Guid workflowId, Hashtable beforeProperties, Hashtable afterProperties)
		: base(workflowId, null, null)
	{
		this.workflowId = workflowId;
		this.beforeProperties = beforeProperties;
		this.afterProperties = afterProperties;
	}

	internal SPItemEventArgs(Guid workflowId, IPendingWork workHandler, object workItem)
		: base(workflowId, workHandler, workItem)
	{
	}
}
