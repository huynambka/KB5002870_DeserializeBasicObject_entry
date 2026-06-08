using System;

namespace Microsoft.Office.Project.Server.Library;

public class Reporting
{
	public enum AssignmentType
	{
		NormalAssignment = 0,
		WorkOnlyAssignment = 1,
		FixedCostAssignment = 2,
		FixedCostWorkOnlyAssignment = 3,
		EmptyAssignment = 4,
		FixedCostGeneratedAssignment = 100,
		ResourcePlanAssignment = 101
	}

	public enum RefreshJobStatus
	{
		NeverStarted,
		Succeded,
		FailedNotLocked,
		FailedLocked,
		InProgress,
		StoppingDueToPendingDuplicate
	}

	[Flags]
	public enum WSSReportingSyncTypes
	{
		Issues = 1,
		Risks = 2,
		Deliverables = 4,
		Documents = 8,
		All = 0xF
	}

	public enum TimesheetCustomFieldOrigin
	{
		Unknown,
		Task,
		AssignmentTask,
		Resource,
		AssignmentResource
	}

	public class AdminItem
	{
		public static readonly Guid RefreshEpmUID = new Guid("C795E698-6248-4fa4-A788-6B605EEDCFA6");

		public static readonly Guid RefreshTimesheetUID = new Guid("E3757B60-8571-4a85-9C1A-708A5B01571B");

		public static readonly Guid RefreshWssUID = new Guid("6A36DAF8-B9E6-440e-8ABC-94CE818E9E34");
	}

	public const string strCost = "100.0";

	public const string strWork = "60000.0";

	public const string strDuration = "600.0";

	public const string strUnits = "100.0";

	public const string ColumnPoolTableCapacityReached = "CPMaxCapacityReached";

	public static readonly decimal Cost = 100.0m;

	public static readonly decimal Work = 60000.0m;

	public static readonly decimal Duration = 600.0m;

	public static readonly decimal Units = 100.0m;

	public static readonly Guid const_ProjectTimesheetAdminUID = new Guid("0000cf75-fb12-4ffc-a404-aec4f3258a9c");

	public static readonly Guid const_ProjectTimesheetAdminSummaryTaskUID = new Guid("00009282-777c-4215-8f7d-7396ffe1a684");

	public static readonly Guid const_NoClassTimesheetUID = new Guid("000047df-f395-462a-a1f2-7011fef3a122");

	public static readonly Guid TimesheetEntityUID = new Guid("BCC4636C-A59F-42C5-9DA0-BF081B7CC2DC");
}
