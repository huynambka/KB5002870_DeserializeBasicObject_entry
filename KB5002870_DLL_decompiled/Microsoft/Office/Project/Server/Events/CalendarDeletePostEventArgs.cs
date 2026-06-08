using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CalendarDeletePostEventArgs : PostEventArgs
{
	private Guid[] _calendarGuids;

	public Guid[] Calendars => _calendarGuids;

	protected CalendarDeletePostEventArgs()
	{
	}

	public CalendarDeletePostEventArgs(Guid[] calendars)
	{
		_calendarGuids = calendars;
	}
}
