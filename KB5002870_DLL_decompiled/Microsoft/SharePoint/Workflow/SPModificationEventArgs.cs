using System;
using System.Security.Permissions;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPModificationEventArgs : ExternalDataEventArgs
{
	public Guid modificationId;

	public string user;

	public string data;

	internal SPModificationEventArgs(Guid modificationId, string user, string data)
		: base(Guid.Empty, null, null)
	{
		this.modificationId = modificationId;
		this.user = user;
		this.data = data;
	}

	internal SPModificationEventArgs(Guid workflowId, IPendingWork workHandler, object workItem)
		: base(workflowId, workHandler, workItem)
	{
	}
}
