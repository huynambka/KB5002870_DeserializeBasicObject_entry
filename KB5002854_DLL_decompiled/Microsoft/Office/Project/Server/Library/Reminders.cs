namespace Microsoft.Office.Project.Server.Library;

public class Reminders
{
	public enum Type
	{
		TaskReminder,
		TimesheetResourceLateReminder,
		TimesheetLateReminder,
		AdminTasksUpdatesToApproveReminder,
		AdminTimesheetsPendingApprovalReminder,
		AdminTimeOffRequestsToApproveReminder,
		StatusReportReminder,
		IssueReminder,
		RiskReminder,
		ProjectTimesheetLinesPendingApprovalReminder
	}

	public const int Count = 10;
}
