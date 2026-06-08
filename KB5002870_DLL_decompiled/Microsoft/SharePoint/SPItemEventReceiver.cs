using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPItemEventReceiver : SPEventReceiverBase
{
	private void BaseItemEventReceiver(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		properties.Status = SPEventReceiverStatus.Continue;
	}

	public virtual void ItemAdding(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemUpdating(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemDeleting(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemCheckingIn(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemCheckingOut(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemUncheckingOut(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemAttachmentAdding(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemAttachmentDeleting(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemFileMoving(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemVersionDeleting(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemAdded(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemUpdated(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemDeleted(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemCheckedIn(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemCheckedOut(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemUncheckedOut(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemAttachmentAdded(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemAttachmentDeleted(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemFileMoved(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemFileConverted(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ItemVersionDeleted(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}

	public virtual void ContextEvent(SPItemEventProperties properties)
	{
		BaseItemEventReceiver(properties);
	}
}
