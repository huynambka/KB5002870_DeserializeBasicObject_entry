using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportBaseCalendarSyncMessageEx : ReportingBaseMessage
{
	public Guid CalendarUID => m_itemUID;

	public ReportBaseCalendarSyncMessageEx(Guid calendarUid, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, calendarUid, isPartOfRefresh)
	{
	}

	public override string ToString()
	{
		return string.Concat("CalendarUID='", CalendarUID, "'");
	}
}
