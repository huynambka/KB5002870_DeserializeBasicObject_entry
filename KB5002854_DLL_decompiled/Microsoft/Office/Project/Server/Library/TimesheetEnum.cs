using System.Runtime.InteropServices;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct TimesheetEnum
{
	public enum Process
	{
		Approve,
		Reject
	}

	public enum LineStatus
	{
		Pending,
		Approved,
		Rejected,
		NotApplicable,
		PendingApproval
	}

	public enum Status
	{
		InProgress,
		Submitted,
		Acceptable,
		Approved,
		Rejected,
		PendingSubmit
	}

	public enum QueueJobStatus
	{
		Passed,
		Pending,
		Failed
	}

	public enum Navigation
	{
		Current,
		Previous,
		Next
	}

	public enum Action
	{
		Submit,
		PendingApproval,
		Approve,
		Reject
	}

	public enum ActionState
	{
		Current,
		History,
		All
	}

	public enum AuditResType
	{
		Invalid = 0,
		Owner = 2,
		Surrogate = 4,
		FinalApprover = 8,
		PreviousApprover = 16,
		Accepter = 32,
		Adjuster = 64,
		FinalApproverAdjuster = 72,
		AccepterAdjuster = 96,
		Reviewer = 128
	}

	public enum AuditType
	{
		ByResource,
		ByAdjuster,
		ByBoth
	}

	public enum AuditOperationType
	{
		Delete,
		Add
	}

	public enum PreloadType
	{
		None,
		AdminTimes,
		Projects,
		AdminTimesAndProjects,
		Assignments,
		AdminTimesAndAssignments,
		ProjectsAndAssignments,
		All,
		Default
	}

	public enum ProjectTimesheetLineQueryType
	{
		StatusManagerLineItems,
		ApprovedLineItems,
		AllApprovedLineItems
	}

	public enum EntryMode
	{
		Daily,
		Weekly
	}

	[ClientCallableType(ServerTypeId = "AD1936DB-E776-4018-B186-B41428D31BF1", Name = "TimeSheetValidationType")]
	public enum ValidationType
	{
		Unverified,
		Verified,
		ProjectLevel
	}

	public enum LineClassState
	{
		Enabled,
		Disabled,
		All
	}

	public enum LineClassType
	{
		Regular,
		NonWork,
		NonProject,
		AllNonProject,
		All
	}

	public enum PeriodState
	{
		Open,
		Closed,
		All
	}

	public enum ListSelect
	{
		InProgress = 1,
		Submitted = 2,
		Acceptable = 4,
		Approved = 8,
		Rejected = 16,
		AllExisting = 31,
		AllPeriods = 32,
		CreatedByMe = 64,
		PendingSubmit = 128
	}

	public enum TimeSheetDefaultDisplay : byte
	{
		DoNotUseStandardOverTimeAndNonBillable = 0,
		UseStandardOverTimeAndNonBillable = 7
	}

	public enum PreloadOptionsForTimeSheet : byte
	{
		PreloadAdminTimes,
		PreloadAdminTimesAndAssignments,
		PreloadAdminTimesAndProjects
	}

	public enum WorkReportingUnits : byte
	{
		Hours,
		Days
	}

	public enum DefaultDataEntryMode : byte
	{
		Days,
		Weeks
	}
}
