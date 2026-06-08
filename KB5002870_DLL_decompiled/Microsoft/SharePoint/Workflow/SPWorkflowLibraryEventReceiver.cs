using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[Obsolete("SPWorkflowLibraryEventReceiver is a deprecated class.")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWorkflowLibraryEventReceiver : SPItemEventReceiver
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPWorkflowLibraryEventReceiver()
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemAdded(SPItemEventProperties properties)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemUpdated(SPItemEventProperties properties)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemFileMoved(SPItemEventProperties properties)
	{
	}
}
