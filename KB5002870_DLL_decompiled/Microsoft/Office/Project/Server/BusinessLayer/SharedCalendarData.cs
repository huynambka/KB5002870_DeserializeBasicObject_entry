using System;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SharedCalendarData : ICalData
{
	private ICalendar _calendar;

	private ICalendarNodeConsistency _calendarNC;

	public Guid calGuid
	{
		get
		{
			return _calendar.Guid;
		}
		set
		{
			_calendar.Guid = value;
		}
	}

	public BasicCalendar calInfo
	{
		get
		{
			return _calendarNC.calInfo;
		}
		set
		{
			_calendarNC.calInfo = value;
		}
	}

	public string calendarName
	{
		get
		{
			return _calendarNC.calendarName;
		}
		set
		{
			_calendarNC.calendarName = value;
		}
	}

	public Guid baseCalGuid
	{
		get
		{
			return _calendarNC.baseCalGuid;
		}
		set
		{
			_calendarNC.baseCalGuid = value;
		}
	}

	public bool fIsBase
	{
		get
		{
			return _calendarNC.fIsBase;
		}
		set
		{
			_calendarNC.fIsBase = value;
		}
	}

	public bool fIsBaseline
	{
		get
		{
			return _calendarNC.fIsBaseline;
		}
		set
		{
			_calendarNC.fIsBaseline = value;
		}
	}

	public bool fIsResCal
	{
		get
		{
			return _calendarNC.fIsResCal;
		}
		set
		{
			_calendarNC.fIsResCal = value;
		}
	}

	public bool fHasResChanges
	{
		get
		{
			return _calendarNC.fHasResChanges;
		}
		set
		{
			_calendarNC.fHasResChanges = value;
		}
	}

	public SharedCalendarData(ICalendar calendar, ICalendarNodeConsistency calendarNC)
	{
		_calendar = calendar;
		_calendarNC = calendarNC;
	}

	public static SharedCalendarData Create(ICalendar calendar, ICalendarNodeConsistency calendarNC)
	{
		return new SharedCalendarData(calendar, calendarNC);
	}
}
