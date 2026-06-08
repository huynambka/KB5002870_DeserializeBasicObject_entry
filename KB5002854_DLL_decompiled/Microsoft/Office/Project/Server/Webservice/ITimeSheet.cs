using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("TimeSheet")]
public interface ITimeSheet
{
	[PSIWebMethod("Get a timesheet summary view between a start and finsih date for a resouce", "CustomPermissions", IsReadOnlySafeMethod = true)]
	TimesheetListDataSet ReadTimesheetList(Guid resUID, DateTime startDate, DateTime finishDate, int select);

	[PSIWebMethod("Get a timehseet's header, timesheet lines and its period information based on ResourceUID and PeriodIUID", "CustomPermissions", IsReadOnlySafeMethod = true)]
	TimesheetDataSet ReadTimesheetByPeriod(Guid resUID, Guid periodUID, TimesheetEnum.Navigation select);

	[PSIWebMethod("Get a timesheets header, timesheet lines and its period information based on TimesheetUID", "CustomPermissions", IsReadOnlySafeMethod = true)]
	TimesheetDataSet ReadTimesheet(Guid tsUID);

	[PSIWebMethod("Get all availabe approvers for a timesheet", "LogOn", IsReadOnlySafeMethod = true)]
	ResourceDataSet ReadTimesheetApprovers(Guid tsUID);

	[PSIWebMethod("Read my resources' late timesheets", "CustomPermissions", IsReadOnlySafeMethod = true)]
	TimesheetListDataSet ReadResourceLateTimesheets(DateTime date);

	[PSIWebMethod("Read my late timesheets", "LogOn", IsReadOnlySafeMethod = true)]
	TimesheetListDataSet ReadLateTimesheets(DateTime date);

	[PSIWebMethod("Delete timesheets.", "CustomPermissions")]
	void QueueDeleteTimesheet(Guid jobUID, Guid tsUID);

	[PSIWebMethod("Submit a timesheet", "CustomPermissions")]
	void QueueSubmitTimesheet(Guid jobUID, Guid tsUID, Guid approverUID, string comment);

	[PSIWebMethod("Review a timesheet", "CustomPermissions")]
	void QueueReviewTimesheet(Guid jobUID, Guid tsUID, Guid nextApproverUID, string comment, TimesheetEnum.Action action);

	[PSIWebMethod("Recall a timesheet", "CustomPermissions")]
	void QueueRecallTimesheet(Guid jobUID, Guid tsUID);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Update a timesheet", "CustomPermissions")]
	void QueueUpdateTimesheet(Guid jobUID, Guid tsUID, TimesheetDataSet dsDelta);

	[PSIWebMethod("Approves or rejects a set of non project timesheet lines", "CustomPermissions")]
	void ApproveNonProjectTime(Guid[] approvedTimesheetLines, Guid[] rejectedTimesheetLines);

	[PSIWebMethod("Validate and populate a timesheet line and also preload actuals", "CustomPermissions")]
	void PrepareTimesheetLine(Guid tsUID, ref TimesheetDataSet dsDelta, Guid[] tlsNeedFill);

	[PSIWebMethod("Submit Timesheet Lines for approval", "CustomPermissions")]
	void SubmitTimesheetLines(Guid[] timesheetLines, string comment);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Create a timesheet", "CustomPermissions")]
	void CreateTimesheet(TimesheetDataSet dsDelta, TimesheetEnum.PreloadType preloadType);

	[PSIWebMethod("Read all timesheet pending approval", "CustomPermissions", IsReadOnlySafeMethod = true)]
	TimesheetListDataSet ReadTimesheetsPendingApproval(DateTime start, DateTime finish, Guid[] resUIDs);

	[PSIWebMethod("Read all timesheet pending approval", "LogOn", IsReadOnlySafeMethod = true)]
	TimesheetListDataSet ReadReviewedTimesheets(DateTime start, DateTime finish, Guid[] resUIDs);

	[PSIWebMethod("Get all timesheet pending approval", "CustomPermissions", IsReadOnlySafeMethod = true)]
	TimesheetListDataSet ReadTimesheetsToAdjust(DateTime start, DateTime finish, Guid[] resUIDs);

	[PSIWebMethod("Clean up timesheets", "CleanupProjectServerDatabase")]
	void QueueCleanUpTimesheets(DateTime start, DateTime finish);

	[PSIWebMethod("Read timesheet lines", "ApproveProjectTimesheetLine", IsReadOnlySafeMethod = true)]
	ProjectTimesheetLinesDataSet ReadProjectTimesheetLines(Guid periodUID, TimesheetEnum.ProjectTimesheetLineQueryType qryType);

	[PSIWebMethod("Approves or rejects a set of project timesheet lines", "ApproveProjectTimesheetLine")]
	void ApproveProjectTimesheetLines(Guid[] approvedTimesheetLines, Guid[] rejectedTimesheetLines, string comment);
}
