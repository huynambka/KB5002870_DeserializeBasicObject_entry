using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("Statusing")]
public interface IStatusing
{
	[PSIWebMethod("Delete statusing information for a set of projects.", "CleanupProjectServerDatabase")]
	void DeleteStatusingInformationForProject(Guid[] projectID, DateTime minDate, DateTime maxDate);

	[PSIWebMethod("Get summary information for submitted status updates.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusApprovalDataSet ReadStatusApprovalsSubmitted(bool includeTasks);

	[PSIWebMethod("Find the list of changes associated with a submitted status update.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusApprovalTransactionDetailsDataSet ReadTransactionDetails(Guid updateID);

	[PSIWebMethod("Find the list of changes associated with a submitted assignement.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusApprovalTransactionDetailsDataSet ReadStatusApprovalDetails(Guid assignmentID);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Set accept/reject state for submitted status updates.", "CustomPermissions")]
	void UpdateStatusApprovals(StatusApprovalDataSet dataSet);

	[PSIWebMethod("Apply accepted/rejected status updates to the draft store.", "CustomPermissions")]
	StatusTransactionDataSet QueueApplyStatusApprovals(Guid jobID, string comment);

	[PSIWebMethod("Get pending status updates approved by the specified user.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusApprovalDataSet ReadStatusApprovalsInProcess(Guid userID);

	[PSIWebMethod("Delete the history of status updates approved by the specified user.", "ViewApprovals")]
	void DeleteStatusApprovalHistories(Guid[] historyUids);

	[PSIWebMethod("Applies changes to saved assignments based on an xml delta of those changes and optionally submits those assignments.", "LogOn")]
	void UpdateStatus(string changexml);

	[PSIWebMethod("Submits modified saved assignments to the PM for approval.  Pass in null to submit all changed assignments, or an array of specific assignments to submit.", "CustomPermissions")]
	void SubmitStatus(Guid[] updateGuids, string comment);

	[PSIWebMethod("Sets the remaining, total and actual work durations of an assignment at once.", "LogOn")]
	int SetAssignmentWorkData(string changeXML);

	[PSIWebMethod("Creates a new saved task with the given name, under the given project and summary task, with the given start/end dates.", "CustomPermissions")]
	void CreateNewAssignment(string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, bool fAddToTimesheet, bool fSubmit, string sComment);

	[PSIWebMethod("Returns one table containing tasks scheduled to finish before given assignment can start, and another table containing tasks dependent on given assignment's finish date.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusingAssignmentDependenciesDataSet ReadAssignmentDependencies(Guid p0);

	[PSIWebMethod("Returns a dataset containing the summary task hierarchy based on a given task ID.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	SummaryTaskPathDataSet ReadSummaryTaskPath(Guid p0);

	[PSIWebMethod("Gets Statusing data for the current user.  Pass in a guid of a specific assignment, or Guid.Empty for all assignments the current resource owns.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusingDataSet ReadStatus(Guid assnid, DateTime mindate, DateTime maxdate);

	[PSIWebMethod("Gets Statusing data for the current user's team resources. ", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusingDataSet ReadTeamStatus();

	[PSIWebMethod("Gets a DataSet containing the timephased actuals for a given assignment between the two dates (clipped to the assignment interval, which is specified in minutes).", "CustomPermissions", IsReadOnlySafeMethod = true)]
	StatusingTimephasedActualsDataSet ReadStatusTimephasedData(Guid projid, Guid assnid, DateTime start, DateTime end, long intervalInMinutes);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Delegates one or more assignments to another resource.", "CustomPermissions")]
	void DelegateAssignments(DelegationDataSet assignmentDataSet, DateTime startDate, string comment);

	[PSIWebMethod("Imports the verified tasks in the given timesheet period into statusing, overwriting any existing reported actuals.", "CustomPermissions")]
	void ImportTimesheet(Guid periodUID);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Locks or unlocks the specified tasks.", false, new string[] { "CustomPermissions" })]
	void QueueLockDownTasks(Guid jobUid, Guid projguid, ProjectDataSet delta);

	[PSIWebMethod("Read assignment(s) identified by GUID(s)", "LogOn", IsReadOnlySafeMethod = true)]
	StatusingAssignmentsDataSet ReadAssignments(Guid[] assnUIDs);

	[PSIWebMethod("Returns a byte array containing the entire published note for a task in RTF form.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	byte[] ReadPublishedNoteForTask(Guid taskid);

	[PSIWebMethod("Returns a dataset containing the transaction history of a given assignment, task, or transaction id.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	AssnHistoryDataSet ReadAssignmentHistory(Guid itemid, AssnHistoryItemType itemtype);

	[PSIWebMethod("Returns a dataset containing the user's schedule for a given time period, including non-working time.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ScheduleDataSet ReadMySchedule(DateTime start, DateTime finish);

	[PSIWebMethod("Returns a dataset containing the assignments the current user is able to delegate, based on a filter.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DelegationDataSet ReadAssignmentsForDelegation(DelegationFilterType filter, Guid filterParameter);

	[PSIWebMethod("Returns a dataset containing the lines in the given timesheet period that contain verified assignments. This method is used to generate Import From Timesheet preview data.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ImportTimesheetDataSet ReadImportTimesheetData(Guid periodUID);

	[PSIWebMethod("Returns the number of new assignments for the current user.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	int GetNewTaskCount();

	[PSIWebMethod("Gets Statusing data for a specified user.  Pass in a guid of a specific assignment, or Guid.Empty for all assignments the given resource owns.", "StatusBrokerPermission", IsReadOnlySafeMethod = true)]
	StatusingDataSet ReadStatusForResource(Guid resid, Guid assnid, DateTime mindate, DateTime maxdate);

	[PSIWebMethod("Submits modified saved assignments to the PM for approval for a given resource.  Pass in null to submit all changed assignments, or an array of specific assignments to submit.", "StatusBrokerPermission")]
	void SubmitStatusForResource(Guid resid, Guid[] updateGuids, string comment);

	[PSIWebMethod("Creates a new saved task with the given name, under the given project and summary task, with the given start/end dates or total amount of work.", "CustomPermissions")]
	void CreateNewAssignmentWithWork(string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment);

	[PSIWebMethod("Gets task data for AWIOP", "CustomPermissions", IsReadOnlySafeMethod = true)]
	string ReadTaskDataForAwiopJSON(Guid assnUid);
}
