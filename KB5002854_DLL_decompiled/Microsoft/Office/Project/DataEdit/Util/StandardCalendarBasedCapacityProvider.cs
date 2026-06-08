using System;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.DataEdit.Util;

internal class StandardCalendarBasedCapacityProvider : IResourceCapacityProvider
{
	private CalNode _stdCalendar;

	private long _defaultCapacityPerDay;

	internal StandardCalendarBasedCapacityProvider(CalNode stdCalendar, long defaultCapacityPerDay)
	{
		if (stdCalendar == null)
		{
			throw new ArgumentNullException("stdCalendar");
		}
		_stdCalendar = stdCalendar;
		_defaultCapacityPerDay = defaultCapacityPerDay;
	}

	public double GetCapacity(DateTime start, DateTime end)
	{
		long num = ((CalendarFunctionality)_stdCalendar.calInfo).GetFullDaysWorkTime(start, end) / ((CalendarFunctionality)_stdCalendar.calInfo).GetDefaultDay().TotalWork;
		return Convert.ToDouble(num * _defaultCapacityPerDay);
	}
}
