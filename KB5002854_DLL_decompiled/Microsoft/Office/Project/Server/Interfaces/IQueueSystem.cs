using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/", Name = "QueueSystem")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IQueueSystem
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("The CancelJob method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/CancelJob", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/CancelJobResponse")]
	void CancelJob(Guid jobUID, bool cancelCorrelationJobs, bool cancelSendIncompleteJobs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/CancelJobSimple", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/CancelJobSimpleResponse")]
	void CancelJobSimple(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/CancelCorrelation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/CancelCorrelationResponse")]
	void CancelCorrelation(Guid correlationUID, bool cancelSendIncompleteJobs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetJobCompletionState", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetJobCompletionStateResponse")]
	QueueConstants.JobState GetJobCompletionState(Guid jobUID, out string errorString);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/UnblockCorrelation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/UnblockCorrelationResponse")]
	void UnblockCorrelation(Guid correlationGUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/RetryJob", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/RetryJobResponse")]
	void RetryJob(Guid JobGUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/RetryCorrelation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/RetryCorrelationResponse")]
	void RetryCorrelation(Guid correlationGUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("The QueuePurgeArchivedJobs method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/QueuePurgeArchivedJobs", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/QueuePurgeArchivedJobsResponse")]
	void QueuePurgeArchivedJobs(Guid jobUid, QueueConstants.QueueID queueId, Guid? correlationUID, QueueConstants.QueueMsgType? messageType, int? hoursHistory);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetProposedJobWaitTime", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetProposedJobWaitTimeResponse")]
	int GetProposedJobWaitTime(Guid correlationUID, QueueConstants.QueueMsgType messageType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetJobGroupWaitTime", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetJobGroupWaitTimeResponse")]
	int GetJobGroupWaitTime(Guid trackingID, QueueConstants.QueueMsgType messageType);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetJobGroupWaitTimeSimple", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetJobGroupWaitTimeSimpleResponse")]
	int GetJobGroupWaitTimeSimple(Guid trackingID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetJobWaitTime", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetJobWaitTimeResponse")]
	int GetJobWaitTime(Guid jobID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadAllJobStatusSimple", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadAllJobStatusSimpleResponse")]
	QueueStatusDataSet ReadAllJobStatusSimple(DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadAllJobStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadAllJobStatusResponse")]
	QueueStatusDataSet ReadAllJobStatus(QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadProjectJobStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadProjectJobStatusResponse")]
	QueueStatusDataSet ReadProjectJobStatus(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadMyJobStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadMyJobStatusResponse")]
	QueueStatusDataSet ReadMyJobStatus(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetMyJobCount", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetMyJobCountResponse")]
	int GetMyJobCount(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadJobStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadJobStatusResponse")]
	QueueStatusDataSet ReadJobStatus(QueueStatusRequestDataSet qsrDS, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadJobStatusSimple", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadJobStatusSimpleResponse")]
	QueueStatusDataSet ReadJobStatusSimple(Guid[] jobUIDs, bool includeWaitTime);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetJobCount", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/GetJobCountResponse")]
	int GetJobCount(Guid[] CorrelationGUIDs, QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("The ReadQueueConfiguration method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadQueueConfiguration", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/ReadQueueConfigurationResponse")]
	string ReadQueueConfiguration(QueueConstants.QueueID queueId);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("The SetQueueConfiguration method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/SetQueueConfiguration", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/SetQueueConfigurationResponse")]
	void SetQueueConfiguration(QueueConstants.QueueID queueId, string name, string value);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/PurgeQueueStatistics", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/PurgeQueueStatisticsResponse")]
	void PurgeQueueStatistics(QueueConstants.QueueMsgType[] messageTypes);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/CancelJobAndCorrelation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/CancelJobAndCorrelationResponse")]
	void CancelJobAndCorrelation(Guid jobUID, bool cancelSendIncompleteJobs);
}
