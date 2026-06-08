using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPSecurityEventReceiver : SPEventReceiverBase
{
	private void BaseSecurityEventReceiver(SPSecurityEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		properties.Status = SPEventReceiverStatus.Continue;
	}

	public virtual void GroupAdding(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void GroupUpdating(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void GroupDeleting(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void GroupUserAdding(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void GroupUserDeleting(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void RoleDefinitionAdding(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void RoleDefinitionUpdating(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void RoleDefinitionDeleting(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void RoleAssignmentAdding(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void RoleAssignmentDeleting(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void InheritanceBreaking(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void InheritanceResetting(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void GroupAdded(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void GroupUpdated(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void GroupDeleted(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void GroupUserAdded(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void GroupUserDeleted(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void RoleDefinitionAdded(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void RoleDefinitionUpdated(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void RoleDefinitionDeleted(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void RoleAssignmentAdded(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void RoleAssignmentDeleted(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void InheritanceBroken(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}

	public virtual void InheritanceReset(SPSecurityEventProperties properties)
	{
		BaseSecurityEventReceiver(properties);
	}
}
