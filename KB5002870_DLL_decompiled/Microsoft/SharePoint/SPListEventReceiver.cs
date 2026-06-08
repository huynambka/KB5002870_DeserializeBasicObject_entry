using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPListEventReceiver : SPEventReceiverBase
{
	private void BaseListEventReceiver(SPListEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		properties.Status = SPEventReceiverStatus.Continue;
	}

	public virtual void FieldAdding(SPListEventProperties properties)
	{
		BaseListEventReceiver(properties);
	}

	public virtual void FieldUpdating(SPListEventProperties properties)
	{
		BaseListEventReceiver(properties);
	}

	public virtual void FieldDeleting(SPListEventProperties properties)
	{
		BaseListEventReceiver(properties);
	}

	public virtual void ListAdding(SPListEventProperties properties)
	{
		BaseListEventReceiver(properties);
	}

	public virtual void ListDeleting(SPListEventProperties properties)
	{
		BaseListEventReceiver(properties);
	}

	public virtual void FieldAdded(SPListEventProperties properties)
	{
		BaseListEventReceiver(properties);
	}

	public virtual void FieldUpdated(SPListEventProperties properties)
	{
		BaseListEventReceiver(properties);
	}

	public virtual void FieldDeleted(SPListEventProperties properties)
	{
		BaseListEventReceiver(properties);
	}

	public virtual void ListAdded(SPListEventProperties properties)
	{
		BaseListEventReceiver(properties);
	}

	public virtual void ListDeleted(SPListEventProperties properties)
	{
		BaseListEventReceiver(properties);
	}
}
