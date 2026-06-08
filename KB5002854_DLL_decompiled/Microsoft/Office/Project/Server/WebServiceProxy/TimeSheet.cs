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
public sealed class TimeSheet : WcfWorkflowProxyBase<ITimeSheet>
{
	private IPlatformContext _context;

	private ITimeSheet Impl => new TimeSheetImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public TimesheetListDataSet ReadTimesheetList(Guid resUID, DateTime startDate, DateTime finishDate, int select)
	{
		return Impl.ReadTimesheetList(resUID, startDate, finishDate, select);
	}

	public TimesheetDataSet ReadTimesheetByPeriod(Guid resUID, Guid periodUID, TimesheetEnum.Navigation select)
	{
		return Impl.ReadTimesheetByPeriod(resUID, periodUID, select);
	}

	public TimesheetDataSet ReadTimesheet(Guid tsUID)
	{
		return Impl.ReadTimesheet(tsUID);
	}

	public ResourceDataSet ReadTimesheetApprovers(Guid tsUID)
	{
		return Impl.ReadTimesheetApprovers(tsUID);
	}

	public TimesheetListDataSet ReadResourceLateTimesheets(DateTime date)
	{
		return Impl.ReadResourceLateTimesheets(date);
	}

	public TimesheetListDataSet ReadLateTimesheets(DateTime date)
	{
		return Impl.ReadLateTimesheets(date);
	}

	public void QueueDeleteTimesheet(Guid jobUID, Guid tsUID)
	{
		Impl.QueueDeleteTimesheet(jobUID, tsUID);
	}

	public void QueueSubmitTimesheet(Guid jobUID, Guid tsUID, Guid approverUID, string comment)
	{
		Impl.QueueSubmitTimesheet(jobUID, tsUID, approverUID, comment);
	}

	public void QueueReviewTimesheet(Guid jobUID, Guid tsUID, Guid nextApproverUID, string comment, TimesheetEnum.Action action)
	{
		Impl.QueueReviewTimesheet(jobUID, tsUID, nextApproverUID, comment, action);
	}

	public void QueueRecallTimesheet(Guid jobUID, Guid tsUID)
	{
		Impl.QueueRecallTimesheet(jobUID, tsUID);
	}

	public void QueueUpdateTimesheet(Guid jobUID, Guid tsUID, TimesheetDataSet dsDelta)
	{
		Impl.QueueUpdateTimesheet(jobUID, tsUID, dsDelta);
	}

	public void ApproveNonProjectTime(Guid[] approvedTimesheetLines, Guid[] rejectedTimesheetLines)
	{
		Impl.ApproveNonProjectTime(approvedTimesheetLines, rejectedTimesheetLines);
	}

	public void PrepareTimesheetLine(Guid tsUID, ref TimesheetDataSet dsDelta, Guid[] tlsNeedFill)
	{
		Impl.PrepareTimesheetLine(tsUID, ref dsDelta, tlsNeedFill);
	}

	public void SubmitTimesheetLines(Guid[] timesheetLines, string comment)
	{
		Impl.SubmitTimesheetLines(timesheetLines, comment);
	}

	public void CreateTimesheet(TimesheetDataSet dsDelta, TimesheetEnum.PreloadType preloadType)
	{
		Impl.CreateTimesheet(dsDelta, preloadType);
	}

	public TimesheetListDataSet ReadTimesheetsPendingApproval(DateTime start, DateTime finish, Guid[] resUIDs)
	{
		return Impl.ReadTimesheetsPendingApproval(start, finish, resUIDs);
	}

	public TimesheetListDataSet ReadReviewedTimesheets(DateTime start, DateTime finish, Guid[] resUIDs)
	{
		return Impl.ReadReviewedTimesheets(start, finish, resUIDs);
	}

	public TimesheetListDataSet ReadTimesheetsToAdjust(DateTime start, DateTime finish, Guid[] resUIDs)
	{
		return Impl.ReadTimesheetsToAdjust(start, finish, resUIDs);
	}

	public void QueueCleanUpTimesheets(DateTime start, DateTime finish)
	{
		Impl.QueueCleanUpTimesheets(start, finish);
	}

	public ProjectTimesheetLinesDataSet ReadProjectTimesheetLines(Guid periodUID, TimesheetEnum.ProjectTimesheetLineQueryType qryType)
	{
		return Impl.ReadProjectTimesheetLines(periodUID, qryType);
	}

	public void ApproveProjectTimesheetLines(Guid[] approvedTimesheetLines, Guid[] rejectedTimesheetLines, string comment)
	{
		Impl.ApproveProjectTimesheetLines(approvedTimesheetLines, rejectedTimesheetLines, comment);
	}

	internal TimeSheet(IPlatformContext context)
	{
		_context = context;
	}
}
