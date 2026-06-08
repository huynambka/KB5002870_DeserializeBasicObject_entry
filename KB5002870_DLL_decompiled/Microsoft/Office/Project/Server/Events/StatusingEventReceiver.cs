using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class StatusingEventReceiver : IStatusingEventReceiverRemote
{
	public virtual void OnApplying(PSContextInfo contextInfo, StatusingPreApplyEventArgs e)
	{
	}

	public virtual StatusingPreApplyEventArgs OnApplyingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusingPreApplyEventArgs e)
	{
		return e;
	}

	public virtual void OnApplied(PSContextInfo contextInfo, StatusingPostApplyEventArgs e)
	{
	}

	public virtual void OnAppliedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusingPostApplyEventArgs e)
	{
	}

	public virtual void OnHistoryDeleting(PSContextInfo contextInfo, StatusDeleteHistoryPreEventArgs e)
	{
	}

	public virtual StatusDeleteHistoryPreEventArgs OnHistoryDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteHistoryPreEventArgs e)
	{
		return e;
	}

	public virtual void OnHistoryDeleted(PSContextInfo contextInfo, StatusDeleteHistoryPostEventArgs e)
	{
	}

	public virtual void OnHistoryDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteHistoryPostEventArgs e)
	{
	}

	public virtual void OnStatusUpdating(PSContextInfo contextInfo, StatusUpdatePreEventArgs e)
	{
	}

	public virtual StatusUpdatePreEventArgs OnStatusUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdatePreEventArgs e)
	{
		return e;
	}

	public virtual void OnStatusUpdated(PSContextInfo contextInfo, StatusUpdatePostEventArgs e)
	{
	}

	public virtual void OnStatusUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdatePostEventArgs e)
	{
	}

	public virtual void OnStatusSubmiting(PSContextInfo contextInfo, StatusSubmitPreEventArgs e)
	{
	}

	public virtual StatusSubmitPreEventArgs OnStatusSubmitingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusSubmitPreEventArgs e)
	{
		return e;
	}

	public virtual void OnStatusSubmitted(PSContextInfo contextInfo, StatusSubmitPostEventArgs e)
	{
	}

	public virtual void OnStatusSubmittedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusSubmitPostEventArgs e)
	{
	}

	public virtual void OnAssignmentDeleting(PSContextInfo contextInfo, StatusDeleteTaskPreEventArgs e)
	{
	}

	public virtual StatusDeleteTaskPreEventArgs OnAssignmentDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteTaskPreEventArgs e)
	{
		return e;
	}

	public virtual void OnAssignmentDeleted(PSContextInfo contextInfo, StatusDeleteTaskPostEventArgs e)
	{
	}

	public virtual void OnAssignmentDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteTaskPostEventArgs e)
	{
	}

	public virtual void OnAssignmentDelegating(PSContextInfo contextInfo, StatusDelegateTaskPreEventArgs e)
	{
	}

	public virtual StatusDelegateTaskPreEventArgs OnAssignmentDelegatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDelegateTaskPreEventArgs e)
	{
		return e;
	}

	public virtual void OnAssignmentDelegated(PSContextInfo contextInfo, StatusDelegateTaskPostEventArgs e)
	{
	}

	public virtual void OnAssignmentDelegatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDelegateTaskPostEventArgs e)
	{
	}

	public virtual void OnTaskCreating(PSContextInfo contextInfo, StatusCreateTaskPreEventArgs e)
	{
	}

	public virtual StatusCreateTaskPreEventArgs OnTaskCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusCreateTaskPreEventArgs e)
	{
		return e;
	}

	public virtual void OnTaskCreated(PSContextInfo contextInfo, StatusCreateTaskPostEventArgs e)
	{
	}

	public virtual void OnTaskCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusCreateTaskPostEventArgs e)
	{
	}

	public virtual void OnAssignmentWorkDataSetting(PSContextInfo contextInfo, AssignmentWorkDataSetPreEventArgs e)
	{
	}

	public virtual AssignmentWorkDataSetPreEventArgs OnAssignmentWorkDataSettingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AssignmentWorkDataSetPreEventArgs e)
	{
		return e;
	}

	public virtual void OnAssignmentWorkDataSet(PSContextInfo contextInfo, AssignmentWorkDataSetPostEventArgs e)
	{
	}

	public virtual void OnAssignmentWorkDataSetRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AssignmentWorkDataSetPostEventArgs e)
	{
	}

	public virtual void OnApprovalsUpdating(PSContextInfo contextInfo, StatusUpdateApprovalsPreEventArgs e)
	{
	}

	public virtual StatusUpdateApprovalsPreEventArgs OnApprovalsUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdateApprovalsPreEventArgs e)
	{
		return e;
	}

	public virtual void OnApprovalsUpdated(PSContextInfo contextInfo, StatusUpdateApprovalsPostEventArgs e)
	{
	}

	public virtual void OnApprovalsUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdateApprovalsPostEventArgs e)
	{
	}
}
