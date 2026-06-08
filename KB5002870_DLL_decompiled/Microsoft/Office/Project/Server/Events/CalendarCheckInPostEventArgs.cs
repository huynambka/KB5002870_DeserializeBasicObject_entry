using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CalendarCheckInPostEventArgs : PostEventArgs
{
	private Guid[] _calendarGuids;

	private bool _force;

	public Guid[] Calendars => _calendarGuids;

	public bool Force => _force;

	protected CalendarCheckInPostEventArgs()
	{
	}

	public CalendarCheckInPostEventArgs(Guid[] calendars, bool force)
	{
		_calendarGuids = calendars;
		_force = force;
	}
}
