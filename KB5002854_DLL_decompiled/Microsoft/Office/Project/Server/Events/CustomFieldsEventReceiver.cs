using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class CustomFieldsEventReceiver : ICustomFieldsEventReceiverRemote
{
	public virtual void OnCreating(PSContextInfo contextInfo, CustomFieldsPreEventArgs e)
	{
	}

	public virtual CustomFieldsPreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPreEventArgs e)
	{
		return e;
	}

	public virtual void OnCreated(PSContextInfo contextInfo, CustomFieldsPostEventArgs e)
	{
	}

	public virtual void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPostEventArgs e)
	{
	}

	public virtual void OnDeleting(PSContextInfo contextInfo, CustomFieldsDeletePreEventArgs e)
	{
	}

	public virtual CustomFieldsDeletePreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsDeletePreEventArgs e)
	{
		return e;
	}

	public virtual void OnDeleted(PSContextInfo contextInfo, CustomFieldsDeletePostEventArgs e)
	{
	}

	public virtual void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsDeletePostEventArgs e)
	{
	}

	public virtual void OnUpdating(PSContextInfo contextInfo, CustomFieldsPreEventArgs e)
	{
	}

	public virtual CustomFieldsPreEventArgs OnUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPreEventArgs e)
	{
		return e;
	}

	public virtual void OnUpdated(PSContextInfo contextInfo, CustomFieldsPostEventArgs e)
	{
	}

	public virtual void OnUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsPostEventArgs e)
	{
	}

	public virtual void OnCheckingOut(PSContextInfo contextInfo, CustomFieldsCheckOutPreEventArgs e)
	{
	}

	public virtual CustomFieldsCheckOutPreEventArgs OnCheckingOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckOutPreEventArgs e)
	{
		return e;
	}

	public virtual void OnCheckedOut(PSContextInfo contextInfo, CustomFieldsCheckOutPostEventArgs e)
	{
	}

	public virtual void OnCheckedOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckOutPostEventArgs e)
	{
	}

	public virtual void OnCheckingIn(PSContextInfo contextInfo, CustomFieldsCheckInPreEventArgs e)
	{
	}

	public virtual CustomFieldsCheckInPreEventArgs OnCheckingInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckInPreEventArgs e)
	{
		return e;
	}

	public virtual void OnCheckedIn(PSContextInfo contextInfo, CustomFieldsCheckInPostEventArgs e)
	{
	}

	public virtual void OnCheckedInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CustomFieldsCheckInPostEventArgs e)
	{
	}
}
