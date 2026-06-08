using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetDeleteMessage
{
	private Guid m_timesheetUid;

	public Guid TimesheetUid => m_timesheetUid;

	public ReportTimesheetDeleteMessage(Guid timesheetUid)
	{
		m_timesheetUid = timesheetUid;
	}

	public override string ToString()
	{
		return string.Concat("TimesheetUid='", TimesheetUid, "'");
	}
}
