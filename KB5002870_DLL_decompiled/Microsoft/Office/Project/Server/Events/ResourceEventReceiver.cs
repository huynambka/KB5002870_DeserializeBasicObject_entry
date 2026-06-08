using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class ResourceEventReceiver : IResourceEventReceiverRemote
{
	public virtual void OnCreating(PSContextInfo contextInfo, ResourceCreatePreEventArgs e)
	{
	}

	public virtual ResourceCreatePreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCreatePreEventArgs e)
	{
		return e;
	}

	public virtual void OnCreated(PSContextInfo contextInfo, ResourceCreatePostEventArgs e)
	{
	}

	public virtual void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCreatePostEventArgs e)
	{
	}

	public virtual void OnDeleting(PSContextInfo contextInfo, ResourceDeletePreEventArgs e)
	{
	}

	public virtual ResourceDeletePreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeletePreEventArgs e)
	{
		return e;
	}

	public virtual void OnDeleted(PSContextInfo contextInfo, ResourceDeletePostEventArgs e)
	{
	}

	public virtual void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeletePostEventArgs e)
	{
	}

	public virtual void OnDeactivating(PSContextInfo contextInfo, ResourceDeactivatePreEventArgs e)
	{
	}

	public virtual ResourceDeactivatePreEventArgs OnDeactivatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeactivatePreEventArgs e)
	{
		return e;
	}

	public virtual void OnDeactivated(PSContextInfo contextInfo, ResourceDeactivatePostEventArgs e)
	{
	}

	public virtual void OnDeactivatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceDeactivatePostEventArgs e)
	{
	}

	public virtual void OnChanging(PSContextInfo contextInfo, ResourceUpdatePreEventArgs e)
	{
	}

	public virtual ResourceUpdatePreEventArgs OnChangingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceUpdatePreEventArgs e)
	{
		return e;
	}

	public virtual void OnChanged(PSContextInfo contextInfo, ResourceUpdatePostEventArgs e)
	{
	}

	public virtual void OnChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceUpdatePostEventArgs e)
	{
	}

	public virtual void OnActivating(PSContextInfo contextInfo, ResourceActivatePreEventArgs e)
	{
	}

	public virtual ResourceActivatePreEventArgs OnActivatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceActivatePreEventArgs e)
	{
		return e;
	}

	public virtual void OnActivated(PSContextInfo contextInfo, ResourceActivatePostEventArgs e)
	{
	}

	public virtual void OnActivatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceActivatePostEventArgs e)
	{
	}

	public virtual void OnCheckingOut(PSContextInfo contextInfo, ResourceCheckOutPreEventArgs e)
	{
	}

	public virtual ResourceCheckOutPreEventArgs OnCheckingOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckOutPreEventArgs e)
	{
		return e;
	}

	public virtual void OnCheckedOut(PSContextInfo contextInfo, ResourceCheckOutPostEventArgs e)
	{
	}

	public virtual void OnCheckedOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckOutPostEventArgs e)
	{
	}

	public virtual void OnCheckingIn(PSContextInfo contextInfo, ResourceCheckInPreEventArgs e)
	{
	}

	public virtual ResourceCheckInPreEventArgs OnCheckingInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckInPreEventArgs e)
	{
		return e;
	}

	public virtual void OnCheckedIn(PSContextInfo contextInfo, ResourceCheckInPostEventArgs e)
	{
	}

	public virtual void OnCheckedInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourceCheckInPostEventArgs e)
	{
	}

	public virtual void OnSettingAuthorization(PSContextInfo contextInfo, ResourceAuthorizationPreEventArgs e)
	{
	}

	public virtual void OnSetAuthorization(PSContextInfo contextInfo, ResourceAuthorizationPostEventArgs e)
	{
	}
}
