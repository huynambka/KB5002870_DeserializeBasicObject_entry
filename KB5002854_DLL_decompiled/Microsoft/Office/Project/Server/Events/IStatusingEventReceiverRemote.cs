using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface IStatusingEventReceiverRemote
{
	[OperationContract]
	StatusingPreApplyEventArgs OnApplyingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusingPreApplyEventArgs e);

	[OperationContract]
	void OnAppliedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusingPostApplyEventArgs e);

	[OperationContract]
	StatusDeleteHistoryPreEventArgs OnHistoryDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteHistoryPreEventArgs e);

	[OperationContract]
	void OnHistoryDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteHistoryPostEventArgs e);

	[OperationContract]
	StatusUpdatePreEventArgs OnStatusUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdatePreEventArgs e);

	[OperationContract]
	void OnStatusUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdatePostEventArgs e);

	[OperationContract]
	StatusSubmitPreEventArgs OnStatusSubmitingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusSubmitPreEventArgs e);

	[OperationContract]
	void OnStatusSubmittedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusSubmitPostEventArgs e);

	[OperationContract]
	StatusDeleteTaskPreEventArgs OnAssignmentDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteTaskPreEventArgs e);

	[OperationContract]
	void OnAssignmentDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteTaskPostEventArgs e);

	[OperationContract]
	StatusDelegateTaskPreEventArgs OnAssignmentDelegatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDelegateTaskPreEventArgs e);

	[OperationContract]
	void OnAssignmentDelegatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDelegateTaskPostEventArgs e);

	[OperationContract]
	StatusCreateTaskPreEventArgs OnTaskCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusCreateTaskPreEventArgs e);

	[OperationContract]
	void OnTaskCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusCreateTaskPostEventArgs e);

	[OperationContract]
	AssignmentWorkDataSetPreEventArgs OnAssignmentWorkDataSettingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AssignmentWorkDataSetPreEventArgs e);

	[OperationContract]
	void OnAssignmentWorkDataSetRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AssignmentWorkDataSetPostEventArgs e);

	[OperationContract]
	StatusUpdateApprovalsPreEventArgs OnApprovalsUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdateApprovalsPreEventArgs e);

	[OperationContract]
	void OnApprovalsUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdateApprovalsPostEventArgs e);
}
