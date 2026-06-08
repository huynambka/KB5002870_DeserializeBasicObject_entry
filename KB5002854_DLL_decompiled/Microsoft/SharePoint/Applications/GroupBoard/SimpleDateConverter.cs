using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class SimpleDateConverter : ISimpleDateConverter
{
	private SPCalendarType m_calendarType;

	private int m_hijriAdjustment;

	public SimpleDateConverter(SPRegionalSettings region)
		: this((SPCalendarType)region.CalendarType, region.AdjustHijriDays)
	{
	}

	public SimpleDateConverter(SPCalendarType calType, int hijriAdjustment)
	{
		m_calendarType = calType;
		m_hijriAdjustment = hijriAdjustment;
	}

	public DateTime ConvertSimpleDate(SimpleDate date)
	{
		if (SPCalendarType.Gregorian != m_calendarType)
		{
			int jDay = SPIntlCal.LocalToJulianDay(m_calendarType, ref date);
			SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, jDay, ref date);
		}
		return new DateTime(date.Year, date.Month, date.Day);
	}

	public SimpleDate ConvertDateTime(DateTime date)
	{
		SimpleDate di = new SimpleDate(date.Year, date.Month, date.Day);
		int jDay = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di);
		SimpleDate di2 = new SimpleDate(date.Year, date.Month, date.Day);
		SPIntlCal.JulianDayToLocal(m_calendarType, jDay, ref di2, m_hijriAdjustment);
		return di2;
	}
}
