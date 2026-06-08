using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportBaseCalendarSyncMessage
{
	private Guid m_calendarUid;

	public Guid CalendarUid => m_calendarUid;

	public ReportBaseCalendarSyncMessage(Guid calendarUid)
	{
		m_calendarUid = calendarUid;
	}

	public override string ToString()
	{
		return string.Concat("CalendarUid='", CalendarUid, "'");
	}
}
