using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class ConcreteTimeCardRange : ITimeCardRange
{
	private DateTime m_startGDate;

	private DateTime m_endGDate;

	private int m_endOfMonth;

	private DateOptions m_dateOptions;

	public DateTime StartDate => m_startGDate;

	public DateTime EndDate => m_endGDate;

	public ConcreteTimeCardRange(DateTime selectedDate, DateOptions dateOptions, int endOfMonth)
	{
		m_dateOptions = dateOptions;
		m_endOfMonth = endOfMonth;
		SimpleDate di = new SimpleDate(selectedDate.Year, selectedDate.Month, selectedDate.Day);
		if (dateOptions.CalendarType != SPCalendarType.Gregorian)
		{
			int jDay = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di);
			SPIntlCal.JulianDayToLocal(dateOptions.CalendarType, jDay, ref di, dateOptions.HijriAdjustment);
		}
		if (endOfMonth + 1 < 15 && di.Day < m_endOfMonth)
		{
			di = m_dateOptions.AddMonths(di, -1);
		}
		di.Day = 1;
		SimpleDate targetMonth = di;
		AdjustStartDate(ref targetMonth);
		SimpleDate targetMonth2 = m_dateOptions.AddMonths(di, 1);
		AdjustStartDate(ref targetMonth2);
		targetMonth2 = m_dateOptions.AddDays(targetMonth2, -1);
		if (dateOptions.CalendarType != SPCalendarType.Gregorian)
		{
			int jDay = SPIntlCal.LocalToJulianDay(dateOptions.CalendarType, ref targetMonth);
			SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, jDay, ref targetMonth, dateOptions.HijriAdjustment);
			jDay = SPIntlCal.LocalToJulianDay(dateOptions.CalendarType, ref targetMonth2);
			SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, jDay, ref targetMonth2, dateOptions.HijriAdjustment);
		}
		m_startGDate = new DateTime(targetMonth.Year, targetMonth.Month, targetMonth.Day);
		m_endGDate = new DateTime(targetMonth2.Year, targetMonth2.Month, targetMonth2.Day);
	}

	private void AdjustStartDate(ref SimpleDate targetMonth)
	{
		if (m_endOfMonth < 15)
		{
			targetMonth = m_dateOptions.AddDays(targetMonth, m_endOfMonth);
			return;
		}
		SimpleDate di = m_dateOptions.AddMonths(targetMonth, -1);
		int num = SPIntlCal.DaysInLocalMonth(m_dateOptions.CalendarType, ref di);
		if (num > m_endOfMonth)
		{
			targetMonth = m_dateOptions.AddDays(di, m_endOfMonth);
		}
	}
}
