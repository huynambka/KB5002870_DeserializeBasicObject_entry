using System;
using System.Collections;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class WeeklyRange : CalendarRange
{
	private int m_totalDays;

	private SimpleDate m_Today;

	private Array m_WeekDaysArray;

	public IList WeekDaysArray => m_WeekDaysArray;

	public WeeklyRange(DateOptions dateOpt, SimpleDate selectedDate)
		: base(dateOpt, selectedDate)
	{
		m_Today = m_DateOptions.Today;
		m_totalDays = 7;
		InitWeekRange();
	}

	private void InitWeekRange()
	{
		SimpleDate di = m_SelectedDate;
		int num = SPIntlCal.LocalToJulianDay(m_DateOptions.CalendarType, ref di, m_DateOptions.HijriAdjustment);
		int num2 = (num + 1) % 7;
		int firstDayOfWeek = m_DateOptions.FirstDayOfWeek;
		int num3 = 0;
		m_jdayStart = num;
		if (num2 != firstDayOfWeek)
		{
			num3 = (num2 - firstDayOfWeek + 7) % 7;
			m_jdayStart -= num3;
		}
		try
		{
			SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, m_jdayStart, ref di, m_DateOptions.HijriAdjustment);
		}
		catch
		{
			di.Year = -1;
		}
		m_jdayEnd = m_jdayStart + m_totalDays - 1;
		SimpleDate di2 = m_SelectedDate;
		try
		{
			SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, m_jdayEnd, ref di2, m_DateOptions.HijriAdjustment);
		}
		catch
		{
			di2.Year = -1;
		}
		if (m_WeekDaysArray == null)
		{
			m_WeekDaysArray = Array.CreateInstance(typeof(SimpleDate), m_totalDays);
		}
		SimpleDate di3 = di;
		for (int i = 0; i < m_totalDays; i++)
		{
			try
			{
				if (di.Year > -1)
				{
					m_WeekDaysArray.SetValue(m_DateOptions.AddDays(di, i), i);
					continue;
				}
				SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, m_jdayStart + i, ref di3, m_DateOptions.HijriAdjustment);
				m_WeekDaysArray.SetValue(di3, i);
			}
			catch (Exception)
			{
				di3.Year = -1;
				m_WeekDaysArray.SetValue(di3, i);
			}
		}
		SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, m_jdayStart, ref m_startDate, m_DateOptions.HijriAdjustment);
		SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, m_jdayEnd, ref m_endDate, m_DateOptions.HijriAdjustment);
	}

	public bool Selected(SimpleDate currDateInWeek)
	{
		return currDateInWeek == m_SelectedDate;
	}

	public bool Today(SimpleDate currDateInWeek)
	{
		return currDateInWeek == m_Today;
	}
}
