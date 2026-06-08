using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CalendarCheckOutPostEventArgs : PostEventArgs
{
	private Guid[] _calendarGuids;

	public Guid[] Calendars => _calendarGuids;

	protected CalendarCheckOutPostEventArgs()
	{
	}

	public CalendarCheckOutPostEventArgs(Guid[] calendars)
	{
		_calendarGuids = calendars;
	}
}
