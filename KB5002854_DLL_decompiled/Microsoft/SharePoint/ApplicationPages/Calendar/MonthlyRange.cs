using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class MonthlyRange : CalendarRange
{
	private int m_preDays;

	private int m_totalDays;

	private int m_MonthDays;

	public int WeekCount => m_totalDays / 7;

	public MonthlyRange(DateOptions dateOpt, SimpleDate selectedDate)
		: base(dateOpt, selectedDate)
	{
		InitMonthRange();
	}

	public void AdjustCurrentDate(ref SimpleDate dateCur, int iweek, int iday)
	{
		if (7 * iweek + iday == m_preDays)
		{
			dateCur = m_SelectedDate;
			dateCur.Day = 1;
		}
		else if (7 * iweek + iday == m_preDays + m_MonthDays)
		{
			dateCur = m_endDate;
			dateCur.Day = 1;
		}
	}

	public void InitMonthRange()
	{
		m_MonthDays = SPIntlCal.DaysInLocalMonth(m_DateOptions.CalendarType, ref m_SelectedDate, m_DateOptions.HijriAdjustment);
		m_startDate = m_SelectedDate;
		m_startDate.Day = 1;
		int num = SPIntlCal.LocalToJulianDay(m_DateOptions.CalendarType, ref m_startDate, m_DateOptions.HijriAdjustment);
		int num2 = (num + 1) % 7;
		int firstDayOfWeek = m_DateOptions.FirstDayOfWeek;
		m_preDays = 0;
		m_jdayStart = num;
		if (num2 != firstDayOfWeek)
		{
			m_preDays = (num2 - firstDayOfWeek + 7) % 7;
			m_jdayStart -= m_preDays;
			try
			{
				SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, m_jdayStart, ref m_startDate, m_DateOptions.HijriAdjustment);
			}
			catch (ArgumentOutOfRangeException)
			{
				m_startDate.Year = -1;
			}
		}
		m_totalDays = 7 * ((m_MonthDays + m_preDays + 6) / 7);
		m_jdayEnd = m_jdayStart + m_totalDays - 1;
		m_endDate = m_SelectedDate;
		try
		{
			SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, m_jdayEnd, ref m_endDate, m_DateOptions.HijriAdjustment);
		}
		catch (ArgumentOutOfRangeException)
		{
			m_endDate.Year = -1;
		}
	}
}
