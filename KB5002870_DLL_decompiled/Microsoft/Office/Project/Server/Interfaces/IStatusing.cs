using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/", Name = "Statusing")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IStatusing
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/DeleteStatusingInformationForProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/DeleteStatusingInformationForProjectResponse")]
	void DeleteStatusingInformationForProject(Guid[] projectID, DateTime minDate, DateTime maxDate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadStatusApprovalsSubmitted", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadStatusApprovalsSubmittedResponse")]
	StatusApprovalDataSet ReadStatusApprovalsSubmitted(bool includeTasks);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadTransactionDetails", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadTransactionDetailsResponse")]
	StatusApprovalTransactionDetailsDataSet ReadTransactionDetails(Guid updateID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadStatusApprovalDetails", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadStatusApprovalDetailsResponse")]
	StatusApprovalTransactionDetailsDataSet ReadStatusApprovalDetails(Guid assignmentID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/UpdateStatusApprovals", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/UpdateStatusApprovalsResponse")]
	void UpdateStatusApprovals(StatusApprovalDataSet dataSet);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/QueueApplyStatusApprovals", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/QueueApplyStatusApprovalsResponse")]
	StatusTransactionDataSet QueueApplyStatusApprovals(Guid jobID, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadStatusApprovalsInProcess", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadStatusApprovalsInProcessResponse")]
	StatusApprovalDataSet ReadStatusApprovalsInProcess(Guid userID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/DeleteStatusApprovalHistories", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/DeleteStatusApprovalHistoriesResponse")]
	void DeleteStatusApprovalHistories(Guid[] historyUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/UpdateStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/UpdateStatusResponse")]
	void UpdateStatus(string changexml);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/SubmitStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/SubmitStatusResponse")]
	void SubmitStatus(Guid[] updateGuids, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/SetAssignmentWorkData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/SetAssignmentWorkDataResponse")]
	int SetAssignmentWorkData(string changeXML);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/CreateNewAssignment", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/CreateNewAssignmentResponse")]
	void CreateNewAssignment(string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, bool fAddToTimesheet, bool fSubmit, string sComment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadAssignmentDependencies", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadAssignmentDependenciesResponse")]
	StatusingAssignmentDependenciesDataSet ReadAssignmentDependencies(Guid p0);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadSummaryTaskPath", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadSummaryTaskPathResponse")]
	SummaryTaskPathDataSet ReadSummaryTaskPath(Guid p0);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadStatusResponse")]
	StatusingDataSet ReadStatus(Guid assnid, DateTime mindate, DateTime maxdate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadTeamStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadTeamStatusResponse")]
	StatusingDataSet ReadTeamStatus();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadStatusTimephasedData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadStatusTimephasedDataResponse")]
	StatusingTimephasedActualsDataSet ReadStatusTimephasedData(Guid projid, Guid assnid, DateTime start, DateTime end, long intervalInMinutes);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/DelegateAssignments", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/DelegateAssignmentsResponse")]
	void DelegateAssignments(DelegationDataSet assignmentDataSet, DateTime startDate, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ImportTimesheet", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ImportTimesheetResponse")]
	void ImportTimesheet(Guid periodUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/QueueLockDownTasks", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/QueueLockDownTasksResponse")]
	void QueueLockDownTasks(Guid jobUid, Guid projguid, ProjectDataSet delta);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadAssignments", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadAssignmentsResponse")]
	StatusingAssignmentsDataSet ReadAssignments(Guid[] assnUIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadPublishedNoteForTask", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadPublishedNoteForTaskResponse")]
	byte[] ReadPublishedNoteForTask(Guid taskid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadAssignmentHistory", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadAssignmentHistoryResponse")]
	AssnHistoryDataSet ReadAssignmentHistory(Guid itemid, AssnHistoryItemType itemtype);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadMySchedule", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadMyScheduleResponse")]
	ScheduleDataSet ReadMySchedule(DateTime start, DateTime finish);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadAssignmentsForDelegation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadAssignmentsForDelegationResponse")]
	DelegationDataSet ReadAssignmentsForDelegation(DelegationFilterType filter, Guid filterParameter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadImportTimesheetData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadImportTimesheetDataResponse")]
	ImportTimesheetDataSet ReadImportTimesheetData(Guid periodUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/GetNewTaskCount", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/GetNewTaskCountResponse")]
	int GetNewTaskCount();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadStatusForResource", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadStatusForResourceResponse")]
	StatusingDataSet ReadStatusForResource(Guid resid, Guid assnid, DateTime mindate, DateTime maxdate);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/SubmitStatusForResource", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/SubmitStatusForResourceResponse")]
	void SubmitStatusForResource(Guid resid, Guid[] updateGuids, string comment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/CreateNewAssignmentWithWork", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/CreateNewAssignmentWithWorkResponse")]
	void CreateNewAssignmentWithWork(string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadTaskDataForAwiopJSON", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/ReadTaskDataForAwiopJSONResponse")]
	string ReadTaskDataForAwiopJSON(Guid assnUid);
}
