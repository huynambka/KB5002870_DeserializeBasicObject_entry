using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPEventReceiverBase
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("Use EventFiringEnabled")]
	protected bool EventFiringDisabled => SPEventManager.EventFiringDisabled;

	protected bool EventFiringEnabled
	{
		get
		{
			return !SPEventManager.EventFiringDisabled;
		}
		set
		{
			SPEventManager.EventFiringDisabled = !value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("Use EventFiringEnabled")]
	protected void EnableEventFiring()
	{
		SPEventManager.EventFiringDisabled = false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("Use EventFiringEnabled")]
	protected void DisableEventFiring()
	{
		SPEventManager.EventFiringDisabled = true;
	}
}
