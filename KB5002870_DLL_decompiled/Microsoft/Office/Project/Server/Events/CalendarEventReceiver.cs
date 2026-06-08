using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class CalendarEventReceiver : ICalendarEventReceiverRemote
{
	public virtual void OnCreating(PSContextInfo contextInfo, CalendarPreEventArgs e)
	{
	}

	public virtual CalendarPreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPreEventArgs e)
	{
		return e;
	}

	public virtual void OnCreated(PSContextInfo contextInfo, CalendarPostEventArgs e)
	{
	}

	public virtual void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPostEventArgs e)
	{
	}

	public virtual void OnDeleting(PSContextInfo contextInfo, CalendarDeletePreEventArgs e)
	{
	}

	public virtual CalendarDeletePreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarDeletePreEventArgs e)
	{
		return e;
	}

	public virtual void OnDeleted(PSContextInfo contextInfo, CalendarDeletePostEventArgs e)
	{
	}

	public virtual void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarDeletePostEventArgs e)
	{
	}

	public virtual void OnChanging(PSContextInfo contextInfo, CalendarPreEventArgs e)
	{
	}

	public virtual CalendarPreEventArgs OnChangingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPreEventArgs e)
	{
		return e;
	}

	public virtual void OnChanged(PSContextInfo contextInfo, CalendarPostEventArgs e)
	{
	}

	public virtual void OnChangedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarPostEventArgs e)
	{
	}

	public virtual void OnCheckingOut(PSContextInfo contextInfo, CalendarCheckOutPreEventArgs e)
	{
	}

	public virtual CalendarCheckOutPreEventArgs OnCheckingOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckOutPreEventArgs e)
	{
		return e;
	}

	public virtual void OnCheckedOut(PSContextInfo contextInfo, CalendarCheckOutPostEventArgs e)
	{
	}

	public virtual void OnCheckedOutRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckOutPostEventArgs e)
	{
	}

	public virtual void OnCheckingIn(PSContextInfo contextInfo, CalendarCheckInPreEventArgs e)
	{
	}

	public virtual CalendarCheckInPreEventArgs OnCheckingInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckInPreEventArgs e)
	{
		return e;
	}

	public virtual void OnCheckedIn(PSContextInfo contextInfo, CalendarCheckInPostEventArgs e)
	{
	}

	public virtual void OnCheckedInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CalendarCheckInPostEventArgs e)
	{
	}
}
