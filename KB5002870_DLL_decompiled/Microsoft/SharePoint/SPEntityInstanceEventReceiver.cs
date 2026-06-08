using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPEntityInstanceEventReceiver : SPEventReceiverBase
{
	private void BaseEntityInstanceEventReceiver(SPEntityInstanceEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		properties.Status = SPEventReceiverStatus.Continue;
	}

	public virtual void EntityInstanceAdded(SPEntityInstanceEventProperties properties)
	{
		BaseEntityInstanceEventReceiver(properties);
	}

	public virtual void EntityInstanceUpdated(SPEntityInstanceEventProperties properties)
	{
		BaseEntityInstanceEventReceiver(properties);
	}

	public virtual void EntityInstanceDeleted(SPEntityInstanceEventProperties properties)
	{
		BaseEntityInstanceEventReceiver(properties);
	}
}
