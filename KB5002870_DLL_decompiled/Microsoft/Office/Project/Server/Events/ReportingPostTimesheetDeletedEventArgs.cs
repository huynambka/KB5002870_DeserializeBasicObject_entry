using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ReportingPostTimesheetDeletedEventArgs : PostEventArgs
{
	private Guid m_timesheetGuid;

	public Guid TimesheetGuid => m_timesheetGuid;

	protected ReportingPostTimesheetDeletedEventArgs()
	{
	}

	public ReportingPostTimesheetDeletedEventArgs(Guid timesheetGuid)
	{
		m_timesheetGuid = timesheetGuid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "TimesheetGuid='{0}'", new object[1] { TimesheetGuid });
	}
}
