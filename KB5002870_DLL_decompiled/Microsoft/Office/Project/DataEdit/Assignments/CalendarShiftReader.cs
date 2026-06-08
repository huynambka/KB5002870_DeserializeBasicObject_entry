using System;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.DataEdit.Assignments;

internal class CalendarShiftReader
{
	private CalendarFunctionality m_calendar;

	private ContourExceptions m_actExceptions;

	private DayInfo m_lastDayInfo;

	private DateTime m_lastQueriedDate;

	public CalendarShiftReader(CalendarFunctionality calendar, ContourExceptions actExceptions)
	{
		m_calendar = calendar;
		m_actExceptions = actExceptions;
		m_lastQueriedDate = DateTime.MinValue;
	}

	public CalendarFunctionality GetCalendar()
	{
		return m_calendar;
	}

	public WorkTimeShift NextShift(DateTime dtFrom)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		int num = 0;
		int num2 = (int)dtFrom.TimeOfDay.TotalMinutes;
		DateTime dateTime = dtFrom;
		DayInfo val;
		if (m_lastDayInfo == null || m_lastQueriedDate != dtFrom.Date)
		{
			val = (m_lastDayInfo = m_calendar.GetDayInfo(new DayType(dtFrom)));
			m_lastQueriedDate = dtFrom.Date;
		}
		else
		{
			val = m_lastDayInfo;
		}
		if (val == null)
		{
			return null;
		}
		int num3 = -1;
		DateTime dateTime2 = WinConst.s_max_date;
		if (m_actExceptions != null && m_actExceptions.NumExceptions > 0)
		{
			num3 = m_actExceptions.FindExceptionIndexAtOrAfter(dtFrom);
			if (num3 != -1)
			{
				dateTime2 = m_actExceptions.ExceptionArray[num3].dtStart;
			}
			if (dateTime2 <= dtFrom)
			{
				return new WorkTimeShift(dtFrom, m_actExceptions.ExceptionArray[num3].dtFinish);
			}
		}
		Shift val2;
		while (true)
		{
			val2 = null;
			if (num < val.ShiftCount)
			{
				val2 = val.GetShift(num);
			}
			if (val2 == null)
			{
				dateTime = dateTime.Date.AddDays(1.0);
				if (dateTime > dateTime2 && num3 != -1)
				{
					return new WorkTimeShift(dateTime2, m_actExceptions.ExceptionArray[num3].dtFinish);
				}
				val = (m_lastDayInfo = m_calendar.GetDayInfo(new DayType(dateTime)));
				m_lastQueriedDate = dateTime;
				if (val == null)
				{
					return null;
				}
				num = 0;
				num2 = 0;
			}
			else
			{
				if (dateTime.Date.AddMinutes(val2.ShiftStart) > dateTime2)
				{
					return new WorkTimeShift(dateTime2, m_actExceptions.ExceptionArray[num3].dtFinish);
				}
				if (val2.ShiftEnd > num2)
				{
					break;
				}
				num++;
			}
		}
		DateTime start = (((double)val2.ShiftStart < dateTime.TimeOfDay.TotalMinutes) ? dateTime : dateTime.Date.AddMinutes(val2.ShiftStart));
		return new WorkTimeShift(start, dateTime.Date.AddMinutes(val2.ShiftEnd));
	}

	internal bool HasWorkTimeAfter(DateTime dtStart)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (m_actExceptions != null && m_actExceptions.FindExceptionIndexAtOrAfter(dtStart) != -1)
		{
			return true;
		}
		bool flag = default(bool);
		m_calendar.GetDateEnd(dtStart, new RelTime(1), ref flag);
		return !flag;
	}
}
