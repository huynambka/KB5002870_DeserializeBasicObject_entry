using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPWebEventReceiver : SPEventReceiverBase
{
	private void BaseWebEventReceiver(SPWebEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		properties.Status = SPEventReceiverStatus.Continue;
	}

	public virtual void SiteDeleting(SPWebEventProperties properties)
	{
		BaseWebEventReceiver(properties);
	}

	public virtual void WebDeleting(SPWebEventProperties properties)
	{
		BaseWebEventReceiver(properties);
	}

	public virtual void WebMoving(SPWebEventProperties properties)
	{
		BaseWebEventReceiver(properties);
	}

	public virtual void SiteMovingFromGeoLocation(SPWebEventProperties properties)
	{
		BaseWebEventReceiver(properties);
	}

	public virtual void WebAdding(SPWebEventProperties properties)
	{
		BaseWebEventReceiver(properties);
	}

	public virtual void SiteDeleted(SPWebEventProperties properties)
	{
		BaseWebEventReceiver(properties);
	}

	public virtual void WebDeleted(SPWebEventProperties properties)
	{
		BaseWebEventReceiver(properties);
	}

	public virtual void WebRestored(SPWebEventProperties properties)
	{
		BaseWebEventReceiver(properties);
	}

	public virtual void WebMoved(SPWebEventProperties properties)
	{
		BaseWebEventReceiver(properties);
	}

	public virtual void WebProvisioned(SPWebEventProperties properties)
	{
		BaseWebEventReceiver(properties);
	}
}
