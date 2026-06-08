using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("QueueSystem")]
public interface IQueueSystem
{
	[Obsolete("The CancelJob method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	[PSIWebMethod("CancelJob", "ManageQueue")]
	void CancelJob(Guid jobUID, bool cancelCorrelationJobs, bool cancelSendIncompleteJobs);

	[PSIWebMethod("CancelJobSimple", "ManageQueue", ExternalMethodName = "CancelJobSimple")]
	void CancelJobSimple(Guid jobUID);

	[PSIWebMethod("CancelCorrelation", "LogOn")]
	void CancelCorrelation(Guid correlationUID, bool cancelSendIncompleteJobs);

	[PSIWebMethod("Get a jobs queue state", "CustomPermissions", IsReadOnlySafeMethod = true)]
	QueueConstants.JobState GetJobCompletionState(Guid jobUID, out string errorString);

	[PSIWebMethod("Unblocks a blocked correlation", "ManageQueue")]
	void UnblockCorrelation(Guid correlationGUID);

	[PSIWebMethod("Retries a failed job", "ManageQueue")]
	void RetryJob(Guid JobGUID);

	[PSIWebMethod("Sets a failed correlation back to ready for processing", "ManageQueue")]
	void RetryCorrelation(Guid correlationGUID);

	[Obsolete("The QueuePurgeArchivedJobs method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	[PSIWebMethod("QueuePurgeArchivedJobs", "CustomPermissions")]
	void QueuePurgeArchivedJobs(Guid jobUid, QueueConstants.QueueID queueId, Guid? correlationUID, QueueConstants.QueueMsgType? messageType, int? hoursHistory);

	[PSIWebMethod("Get expected processing time for a job of a given type", "LogOn", IsReadOnlySafeMethod = true)]
	int GetProposedJobWaitTime(Guid correlationUID, QueueConstants.QueueMsgType messageType);

	[PSIWebMethod("Determines the expected amout of time remaining to process a jobGroup", "ManageQueue", IsReadOnlySafeMethod = true)]
	int GetJobGroupWaitTime(Guid trackingID, QueueConstants.QueueMsgType messageType);

	[PSIWebMethod("Determines the expected amount of time remaining to process a jobGroup", "ManageQueue", IsReadOnlySafeMethod = true)]
	int GetJobGroupWaitTimeSimple(Guid trackingID);

	[PSIWebMethod("Determines the expected amount of time remaining to process a job", "CustomPermissions", IsReadOnlySafeMethod = true)]
	int GetJobWaitTime(Guid jobID);

	[PSIWebMethod("Get status of all jobs", "ManageQueue", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet ReadAllJobStatusSimple(DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[PSIWebMethod("Get status of all jobs", "ManageQueue", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet ReadAllJobStatus(QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[PSIWebMethod("Get status of all jobs for given projects", "CustomPermissions", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet ReadProjectJobStatus(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[PSIWebMethod("Get status of all jobs owned by the caller", "LogOn", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet ReadMyJobStatus(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[PSIWebMethod("Get count of all jobs owned by the caller", "LogOn", IsReadOnlySafeMethod = true)]
	int GetMyJobCount(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Get status of a list of jobs", "ManageQueue", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet ReadJobStatus(QueueStatusRequestDataSet qsrDS, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder);

	[PSIWebMethod("Get status of a list of jobs", "CustomPermissions", IsReadOnlySafeMethod = true)]
	QueueStatusDataSet ReadJobStatusSimple(Guid[] jobUIDs, bool includeWaitTime);

	[PSIWebMethod("Get count of jobs in the queue", "ManageQueue", IsReadOnlySafeMethod = true)]
	int GetJobCount(Guid[] CorrelationGUIDs, QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes);

	[Obsolete("The ReadQueueConfiguration method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	[PSIWebMethod("Return an xml string of all queue settings", false, new string[] { "ManageQueue" })]
	string ReadQueueConfiguration(QueueConstants.QueueID queueId);

	[Obsolete("The SetQueueConfiguration method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	[PSIWebMethod("Set a queue configuration setting", false, new string[] { "ManageQueue" })]
	void SetQueueConfiguration(QueueConstants.QueueID queueId, string name, string value);

	[PSIWebMethod("Clears out statistics for specified message types", false, new string[] { "ManageQueue" })]
	void PurgeQueueStatistics(QueueConstants.QueueMsgType[] messageTypes);

	[PSIWebMethod("CancelJobAndCorrelation", "ManageQueue")]
	void CancelJobAndCorrelation(Guid jobUID, bool cancelSendIncompleteJobs);
}
