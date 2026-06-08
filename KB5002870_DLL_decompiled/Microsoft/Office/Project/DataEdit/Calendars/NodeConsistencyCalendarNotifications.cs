using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.DataEdit.Calendars;

internal class NodeConsistencyCalendarNotifications : CalendarNotifications
{
	private SvrDoc doc;

	public NodeConsistencyCalendarNotifications(SvrDoc doc)
	{
		this.doc = doc;
	}

	public override void ChangedWorkingTime(BasicCalendar calendar)
	{
		doc.GetRscCntr()?.CalendarChanged(calendar);
	}
}
