using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface ITimesheetEventReceiverRemote
{
	[OperationContract]
	TimesheetPreCreateEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreCreateEventArgs e);

	[OperationContract]
	void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e);

	[OperationContract]
	TimesheetPreDeleteEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreDeleteEventArgs e);

	[OperationContract]
	void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e);

	[OperationContract]
	TimesheetPreUpdateEventArgs OnUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreUpdateEventArgs e);

	[OperationContract]
	void OnUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e);

	[OperationContract]
	TimesheetPreSubmitEventArgs OnSubmittingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreSubmitEventArgs e);

	[OperationContract]
	void OnSubmittedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e);

	[OperationContract]
	TimesheetPreRecallEventArgs OnRecallingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreRecallEventArgs e);

	[OperationContract]
	void OnRecalledRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e);

	[OperationContract]
	TimesheetPreReviewEventArgs OnReviewingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreReviewEventArgs e);

	[OperationContract]
	void OnReviewedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e);

	[OperationContract]
	TimesheetLinePreApproveEventArgs OnLineApprovingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetLinePreApproveEventArgs e);

	[OperationContract]
	void OnLineApprovedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetLinePostApproveEventArgs e);
}
