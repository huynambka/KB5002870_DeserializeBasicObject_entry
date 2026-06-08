using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class LookupTableEventReceiver : ILookupTableEventReceiverRemote
{
	public virtual void OnCreating(PSContextInfo contextInfo, LookupTablePreEventArgs e)
	{
	}

	public virtual LookupTablePreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTablePreEventArgs e)
	{
		return e;
	}

	public virtual void OnCreated(PSContextInfo contextInfo, LookupTablePostEventArgs e)
	{
	}

	public virtual void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTablePostEventArgs e)
	{
	}

	public virtual void OnDeleting(PSContextInfo contextInfo, LookupTableDeletePreEventArgs e)
	{
	}

	public virtual LookupTableDeletePreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableDeletePreEventArgs e)
	{
		return e;
	}

	public virtual void OnDeleted(PSContextInfo contextInfo, LookupTableDeletePostEventArgs e)
	{
	}

	public virtual void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableDeletePostEventArgs e)
	{
	}

	public virtual void OnUpdating(PSContextInfo contextInfo, LookupTablePreEventArgs e)
	{
	}

	public virtual LookupTablePreEventArgs OnUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTablePreEventArgs e)
	{
		return e;
	}

	public virtual void OnUpdated(PSContextInfo contextInfo, LookupTablePostEventArgs e)
	{
	}

	public virtual void OnUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTablePostEventArgs e)
	{
	}

	public virtual void OnCheckingOut(PSContextInfo contextInfo, LookupTableCheckOutPreEventArgs e)
	{
	}

	public virtual LookupTableCheckOutPreEventArgs OnCheckingOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckOutPreEventArgs e)
	{
		return e;
	}

	public virtual void OnCheckedOut(PSContextInfo contextInfo, LookupTableCheckOutPostEventArgs e)
	{
	}

	public virtual void OnCheckedOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckOutPostEventArgs e)
	{
	}

	public virtual void OnCheckingIn(PSContextInfo contextInfo, LookupTableCheckInPreEventArgs e)
	{
	}

	public virtual LookupTableCheckInPreEventArgs OnCheckingInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckInPreEventArgs e)
	{
		return e;
	}

	public virtual void OnCheckedIn(PSContextInfo contextInfo, LookupTableCheckInPostEventArgs e)
	{
	}

	public virtual void OnCheckedInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, LookupTableCheckInPostEventArgs e)
	{
	}
}
