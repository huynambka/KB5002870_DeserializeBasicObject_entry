using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class TimesheetEventReceiver : ITimesheetEventReceiverRemote
{
	public virtual void OnCreating(PSContextInfo contextInfo, TimesheetPreCreateEventArgs e)
	{
	}

	public virtual TimesheetPreCreateEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreCreateEventArgs e)
	{
		return e;
	}

	public virtual void OnCreated(PSContextInfo contextInfo, TimesheetPostEventArgs e)
	{
	}

	public virtual void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e)
	{
	}

	public virtual void OnDeleting(PSContextInfo contextInfo, TimesheetPreDeleteEventArgs e)
	{
	}

	public virtual TimesheetPreDeleteEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreDeleteEventArgs e)
	{
		return e;
	}

	public virtual void OnDeleted(PSContextInfo contextInfo, TimesheetPostEventArgs e)
	{
	}

	public virtual void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e)
	{
	}

	public virtual void OnUpdating(PSContextInfo contextInfo, TimesheetPreUpdateEventArgs e)
	{
	}

	public virtual TimesheetPreUpdateEventArgs OnUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreUpdateEventArgs e)
	{
		return e;
	}

	public virtual void OnUpdated(PSContextInfo contextInfo, TimesheetPostEventArgs e)
	{
	}

	public virtual void OnUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e)
	{
	}

	public virtual void OnSubmitting(PSContextInfo contextInfo, TimesheetPreSubmitEventArgs e)
	{
	}

	public virtual TimesheetPreSubmitEventArgs OnSubmittingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreSubmitEventArgs e)
	{
		return e;
	}

	public virtual void OnSubmitted(PSContextInfo contextInfo, TimesheetPostEventArgs e)
	{
	}

	public virtual void OnSubmittedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e)
	{
	}

	public virtual void OnRecalling(PSContextInfo contextInfo, TimesheetPreRecallEventArgs e)
	{
	}

	public virtual TimesheetPreRecallEventArgs OnRecallingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreRecallEventArgs e)
	{
		return e;
	}

	public virtual void OnRecalled(PSContextInfo contextInfo, TimesheetPostEventArgs e)
	{
	}

	public virtual void OnRecalledRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e)
	{
	}

	public virtual void OnReviewing(PSContextInfo contextInfo, TimesheetPreReviewEventArgs e)
	{
	}

	public virtual TimesheetPreReviewEventArgs OnReviewingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreReviewEventArgs e)
	{
		return e;
	}

	public virtual void OnReviewed(PSContextInfo contextInfo, TimesheetPostEventArgs e)
	{
	}

	public virtual void OnReviewedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e)
	{
	}

	public virtual void OnLineApproving(PSContextInfo contextInfo, TimesheetLinePreApproveEventArgs e)
	{
	}

	public virtual TimesheetLinePreApproveEventArgs OnLineApprovingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetLinePreApproveEventArgs e)
	{
		return e;
	}

	public virtual void OnLineApproved(PSContextInfo contextInfo, TimesheetLinePostApproveEventArgs e)
	{
	}

	public virtual void OnLineApprovedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetLinePostApproveEventArgs e)
	{
	}
}
