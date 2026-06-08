using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportTimesheetSaveMessage
{
	private Guid m_timesheetUid;

	public Guid TimesheetUid => m_timesheetUid;

	public ReportTimesheetSaveMessage(Guid timesheetUid)
	{
		m_timesheetUid = timesheetUid;
	}

	public override string ToString()
	{
		return string.Concat("TimesheetUid='", TimesheetUid, "'");
	}
}
