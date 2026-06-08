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
public class SPListItemServiceEventArgs : ExternalDataEventArgs
{
	public Guid id;

	public Guid listId;

	public int itemId;

	public string executor;

	public Hashtable beforeProperties;

	public Hashtable afterProperties;

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal SPListItemServiceEventArgs(Guid id, Guid listId, int itemId, string executor, Hashtable beforeProperties, Hashtable afterProperties)
		: base(Guid.Empty, null, null)
	{
		this.id = id;
		this.listId = listId;
		this.itemId = itemId;
		this.executor = executor;
		this.beforeProperties = beforeProperties;
		this.afterProperties = afterProperties;
	}

	internal SPListItemServiceEventArgs(Guid workflowId, IPendingWork workHandler, object workItem)
		: base(workflowId, workHandler, workItem)
	{
	}
}
