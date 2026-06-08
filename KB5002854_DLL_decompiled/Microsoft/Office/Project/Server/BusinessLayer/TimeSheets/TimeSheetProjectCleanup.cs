using System;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer.TimeSheets;

internal static class TimeSheetProjectCleanup
{
	public static bool RejectPendingTimesheetLinesForProject(IPlatformContext context, Guid deletedProjectUid)
	{
		DataTable dataTable = context.Dal.Operational.Timesheet.PendingTimeSheetLinesForDeletedProject(deletedProjectUid);
		if (dataTable != null && dataTable.Rows != null && dataTable.Rows.Count > 0)
		{
			TimeSheet timeSheet = new TimeSheet(context);
			timeSheet.ApproveProjectTimesheetLines(new Guid[0], (from row in dataTable.Rows.OfType<DataRow>()
				select (Guid)row[0]).ToArray(), PSResourceManager.PSI.GetString("TIMESHEET_REJECT_LINE_FROM_DELETED_PROJECT_COMMENT"));
		}
		return !context.Error.HasErrors;
	}
}
