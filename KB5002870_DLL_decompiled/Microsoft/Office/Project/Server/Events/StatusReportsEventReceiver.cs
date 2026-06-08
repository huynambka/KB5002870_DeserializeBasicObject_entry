using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class StatusReportsEventReceiver : IStatusReportsEventReceiverRemote
{
	public virtual void OnRequestCreating(PSContextInfo contextInfo, StatusReportsPreRequestCreateEventArgs e)
	{
	}

	public virtual StatusReportsPreRequestCreateEventArgs OnRequestCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreRequestCreateEventArgs e)
	{
		return e;
	}

	public virtual void OnRequestCreated(PSContextInfo contextInfo, StatusReportsPostRequestCreateEventArgs e)
	{
	}

	public virtual void OnRequestCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostRequestCreateEventArgs e)
	{
	}

	public virtual void OnRequestUpdating(PSContextInfo contextInfo, StatusReportsPreRequestUpdateEventArgs e)
	{
	}

	public virtual StatusReportsPreRequestUpdateEventArgs OnRequestUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreRequestUpdateEventArgs e)
	{
		return e;
	}

	public virtual void OnRequestUpdated(PSContextInfo contextInfo, StatusReportsPostRequestUpdateEventArgs e)
	{
	}

	public virtual void OnRequestUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostRequestUpdateEventArgs e)
	{
	}

	public virtual void OnResponseCreating(PSContextInfo contextInfo, StatusReportsPreResponseCreateEventArgs e)
	{
	}

	public virtual StatusReportsPreResponseCreateEventArgs OnResponseCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreResponseCreateEventArgs e)
	{
		return e;
	}

	public virtual void OnResponseCreated(PSContextInfo contextInfo, StatusReportsPostResponseCreateEventArgs e)
	{
	}

	public virtual void OnResponseCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostResponseCreateEventArgs e)
	{
	}

	public virtual void OnResponseUpdating(PSContextInfo contextInfo, StatusReportsPreResponseUpdateEventArgs e)
	{
	}

	public virtual StatusReportsPreResponseUpdateEventArgs OnResponseUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreResponseUpdateEventArgs e)
	{
		return e;
	}

	public virtual void OnResponseUpdated(PSContextInfo contextInfo, StatusReportsPostResponseUpdateEventArgs e)
	{
	}

	public virtual void OnResponseUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostResponseUpdateEventArgs e)
	{
	}
}
