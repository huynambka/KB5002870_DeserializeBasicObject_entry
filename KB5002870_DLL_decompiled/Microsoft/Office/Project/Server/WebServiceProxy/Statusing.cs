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
public sealed class Statusing : WcfWorkflowProxyBase<IStatusing>
{
	private IPlatformContext _context;

	private IStatusing Impl => new StatusingImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public void DeleteStatusingInformationForProject(Guid[] projectID, DateTime minDate, DateTime maxDate)
	{
		Impl.DeleteStatusingInformationForProject(projectID, minDate, maxDate);
	}

	public StatusApprovalDataSet ReadStatusApprovalsSubmitted(bool includeTasks)
	{
		return Impl.ReadStatusApprovalsSubmitted(includeTasks);
	}

	public StatusApprovalTransactionDetailsDataSet ReadTransactionDetails(Guid updateID)
	{
		return Impl.ReadTransactionDetails(updateID);
	}

	public StatusApprovalTransactionDetailsDataSet ReadStatusApprovalDetails(Guid assignmentID)
	{
		return Impl.ReadStatusApprovalDetails(assignmentID);
	}

	public void UpdateStatusApprovals(StatusApprovalDataSet dataSet)
	{
		Impl.UpdateStatusApprovals(dataSet);
	}

	public StatusTransactionDataSet QueueApplyStatusApprovals(Guid jobID, string comment)
	{
		return Impl.QueueApplyStatusApprovals(jobID, comment);
	}

	public StatusApprovalDataSet ReadStatusApprovalsInProcess(Guid userID)
	{
		return Impl.ReadStatusApprovalsInProcess(userID);
	}

	public void DeleteStatusApprovalHistories(Guid[] historyUids)
	{
		Impl.DeleteStatusApprovalHistories(historyUids);
	}

	public void UpdateStatus(string changexml)
	{
		Impl.UpdateStatus(changexml);
	}

	public void SubmitStatus(Guid[] updateGuids, string comment)
	{
		Impl.SubmitStatus(updateGuids, comment);
	}

	public int SetAssignmentWorkData(string changeXML)
	{
		return Impl.SetAssignmentWorkData(changeXML);
	}

	public void CreateNewAssignment(string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, bool fAddToTimesheet, bool fSubmit, string sComment)
	{
		Impl.CreateNewAssignment(sName, projGuid, taskGuid, assnGuid, sumTaskGuid, dtStart, dtFinish, fAddToTimesheet, fSubmit, sComment);
	}

	public StatusingAssignmentDependenciesDataSet ReadAssignmentDependencies(Guid p0)
	{
		return Impl.ReadAssignmentDependencies(p0);
	}

	public SummaryTaskPathDataSet ReadSummaryTaskPath(Guid p0)
	{
		return Impl.ReadSummaryTaskPath(p0);
	}

	public StatusingDataSet ReadStatus(Guid assnid, DateTime mindate, DateTime maxdate)
	{
		return Impl.ReadStatus(assnid, mindate, maxdate);
	}

	public StatusingDataSet ReadTeamStatus()
	{
		return Impl.ReadTeamStatus();
	}

	public StatusingTimephasedActualsDataSet ReadStatusTimephasedData(Guid projid, Guid assnid, DateTime start, DateTime end, long intervalInMinutes)
	{
		return Impl.ReadStatusTimephasedData(projid, assnid, start, end, intervalInMinutes);
	}

	public void DelegateAssignments(DelegationDataSet assignmentDataSet, DateTime startDate, string comment)
	{
		Impl.DelegateAssignments(assignmentDataSet, startDate, comment);
	}

	public void ImportTimesheet(Guid periodUID)
	{
		Impl.ImportTimesheet(periodUID);
	}

	public void QueueLockDownTasks(Guid jobUid, Guid projguid, ProjectDataSet delta)
	{
		Impl.QueueLockDownTasks(jobUid, projguid, delta);
	}

	public StatusingAssignmentsDataSet ReadAssignments(Guid[] assnUIDs)
	{
		return Impl.ReadAssignments(assnUIDs);
	}

	public byte[] ReadPublishedNoteForTask(Guid taskid)
	{
		return Impl.ReadPublishedNoteForTask(taskid);
	}

	public AssnHistoryDataSet ReadAssignmentHistory(Guid itemid, AssnHistoryItemType itemtype)
	{
		return Impl.ReadAssignmentHistory(itemid, itemtype);
	}

	public ScheduleDataSet ReadMySchedule(DateTime start, DateTime finish)
	{
		return Impl.ReadMySchedule(start, finish);
	}

	public DelegationDataSet ReadAssignmentsForDelegation(DelegationFilterType filter, Guid filterParameter)
	{
		return Impl.ReadAssignmentsForDelegation(filter, filterParameter);
	}

	public ImportTimesheetDataSet ReadImportTimesheetData(Guid periodUID)
	{
		return Impl.ReadImportTimesheetData(periodUID);
	}

	public int GetNewTaskCount()
	{
		return Impl.GetNewTaskCount();
	}

	public StatusingDataSet ReadStatusForResource(Guid resid, Guid assnid, DateTime mindate, DateTime maxdate)
	{
		return Impl.ReadStatusForResource(resid, assnid, mindate, maxdate);
	}

	public void SubmitStatusForResource(Guid resid, Guid[] updateGuids, string comment)
	{
		Impl.SubmitStatusForResource(resid, updateGuids, comment);
	}

	public void CreateNewAssignmentWithWork(string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment)
	{
		Impl.CreateNewAssignmentWithWork(sName, projGuid, taskGuid, assnGuid, sumTaskGuid, dtStart, dtFinish, actWork, fMilestone, fAddToTimesheet, fSubmit, sComment);
	}

	public string ReadTaskDataForAwiopJSON(Guid assnUid)
	{
		return Impl.ReadTaskDataForAwiopJSON(assnUid);
	}

	internal Statusing(IPlatformContext context)
	{
		_context = context;
	}
}
