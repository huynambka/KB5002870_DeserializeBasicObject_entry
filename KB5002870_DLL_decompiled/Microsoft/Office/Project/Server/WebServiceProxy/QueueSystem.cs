using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class QueueSystem : WcfWorkflowProxyBase<IQueueSystem>
{
	private IPlatformContext _context;

	private IQueueSystem Impl => new QueueSystemImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	[Obsolete("The CancelJob method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	public void CancelJob(Guid jobUID, bool cancelCorrelationJobs, bool cancelSendIncompleteJobs)
	{
		Impl.CancelJob(jobUID, cancelCorrelationJobs, cancelSendIncompleteJobs);
	}

	public void CancelJobSimple(Guid jobUID)
	{
		Impl.CancelJobSimple(jobUID);
	}

	public void CancelCorrelation(Guid correlationUID, bool cancelSendIncompleteJobs)
	{
		Impl.CancelCorrelation(correlationUID, cancelSendIncompleteJobs);
	}

	public QueueConstants.JobState GetJobCompletionState(Guid jobUID, out string errorString)
	{
		return Impl.GetJobCompletionState(jobUID, out errorString);
	}

	public void UnblockCorrelation(Guid correlationGUID)
	{
		Impl.UnblockCorrelation(correlationGUID);
	}

	public void RetryJob(Guid JobGUID)
	{
		Impl.RetryJob(JobGUID);
	}

	public void RetryCorrelation(Guid correlationGUID)
	{
		Impl.RetryCorrelation(correlationGUID);
	}

	[Obsolete("The QueuePurgeArchivedJobs method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	public void QueuePurgeArchivedJobs(Guid jobUid, QueueConstants.QueueID queueId, Guid? correlationUID, QueueConstants.QueueMsgType? messageType, int? hoursHistory)
	{
		Impl.QueuePurgeArchivedJobs(jobUid, queueId, correlationUID, messageType, hoursHistory);
	}

	public int GetProposedJobWaitTime(Guid correlationUID, QueueConstants.QueueMsgType messageType)
	{
		return Impl.GetProposedJobWaitTime(correlationUID, messageType);
	}

	public int GetJobGroupWaitTime(Guid trackingID, QueueConstants.QueueMsgType messageType)
	{
		return Impl.GetJobGroupWaitTime(trackingID, messageType);
	}

	public int GetJobGroupWaitTimeSimple(Guid trackingID)
	{
		return Impl.GetJobGroupWaitTimeSimple(trackingID);
	}

	public int GetJobWaitTime(Guid jobID)
	{
		return Impl.GetJobWaitTime(jobID);
	}

	public QueueStatusDataSet ReadAllJobStatusSimple(DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		return Impl.ReadAllJobStatusSimple(fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
	}

	public QueueStatusDataSet ReadAllJobStatus(QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		return Impl.ReadAllJobStatus(jobStates, messageTypes, fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
	}

	public QueueStatusDataSet ReadProjectJobStatus(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		return Impl.ReadProjectJobStatus(projectGUIDs, messageTypes, JobCompletionStates, fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
	}

	public QueueStatusDataSet ReadMyJobStatus(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		return Impl.ReadMyJobStatus(messageTypes, JobCompletionState, fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
	}

	public int GetMyJobCount(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows)
	{
		return Impl.GetMyJobCount(messageTypes, JobCompletionState, fromDate, toDate, maxRows);
	}

	public QueueStatusDataSet ReadJobStatus(QueueStatusRequestDataSet qsrDS, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		return Impl.ReadJobStatus(qsrDS, includeWaitTime, sortColumn, sortOrder);
	}

	public QueueStatusDataSet ReadJobStatusSimple(Guid[] jobUIDs, bool includeWaitTime)
	{
		return Impl.ReadJobStatusSimple(jobUIDs, includeWaitTime);
	}

	public int GetJobCount(Guid[] CorrelationGUIDs, QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes)
	{
		return Impl.GetJobCount(CorrelationGUIDs, jobStates, messageTypes);
	}

	[Obsolete("The ReadQueueConfiguration method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	public string ReadQueueConfiguration(QueueConstants.QueueID queueId)
	{
		return Impl.ReadQueueConfiguration(queueId);
	}

	[Obsolete("The SetQueueConfiguration method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	public void SetQueueConfiguration(QueueConstants.QueueID queueId, string name, string value)
	{
		Impl.SetQueueConfiguration(queueId, name, value);
	}

	public void PurgeQueueStatistics(QueueConstants.QueueMsgType[] messageTypes)
	{
		Impl.PurgeQueueStatistics(messageTypes);
	}

	public void CancelJobAndCorrelation(Guid jobUID, bool cancelSendIncompleteJobs)
	{
		Impl.CancelJobAndCorrelation(jobUID, cancelSendIncompleteJobs);
	}

	internal QueueSystem(IPlatformContext context)
	{
		_context = context;
	}
}
