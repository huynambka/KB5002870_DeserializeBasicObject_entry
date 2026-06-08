using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMonthlyByDaySchedule : SPSchedule
{
	private WeekOfMonth m_BeginWeek;

	private DayOfWeek m_BeginDay;

	private int m_lBeginHour;

	private int m_lBeginMin;

	private int m_lBeginSec;

	public WeekOfMonth BeginWeek
	{
		get
		{
			return m_BeginWeek;
		}
		set
		{
			m_BeginWeek = value;
		}
	}

	public DayOfWeek BeginDay
	{
		get
		{
			return m_BeginDay;
		}
		set
		{
			m_BeginDay = value;
		}
	}

	public int BeginHour
	{
		get
		{
			return m_lBeginHour;
		}
		set
		{
			if (value < 0 || value > 23)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_lBeginHour = value;
		}
	}

	public int BeginMinute
	{
		get
		{
			return m_lBeginMin;
		}
		set
		{
			if (value < 0 || value > 59)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_lBeginMin = value;
		}
	}

	public int BeginSecond
	{
		get
		{
			return m_lBeginSec;
		}
		set
		{
			if (value < 0 || value > 59)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_lBeginSec = value;
		}
	}

	public override string Description => SPResource.GetString("TimerJobDescMonthly");

	public SPMonthlyByDaySchedule()
	{
		m_BeginWeek = WeekOfMonth.First;
		m_BeginDay = DayOfWeek.Monday;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "monthly at {0} {1} {2}", new object[3]
		{
			FormatWeekOfMonth(m_BeginWeek),
			SPWeeklySchedule.FormatWeekday(m_BeginDay),
			SPDailySchedule.FormatTime(BeginHour, BeginMinute, BeginSecond)
		});
	}

	public override DateTime NextOccurrence(DateTime dt)
	{
		return RoundToDay(dtRound: new DateTime(dt.Year, dt.Month, FindNthWeekday(dt.Year, dt.Month, BeginWeek, BeginDay), BeginHour, BeginMinute, BeginSecond), dt: dt);
	}

	internal string FormatWeekOfMonth(WeekOfMonth weekOfMonth)
	{
		for (int i = 0; i < SPSchedule.s_arrTokenMap.Length; i++)
		{
			if (SPSchedule.s_arrTokenMap[i].token == RecurToken.First)
			{
				return SPSchedule.s_arrTokenMap[(int)(i + weekOfMonth)].strToken;
			}
		}
		return null;
	}

	internal static int FindNthWeekday(int year, int month, WeekOfMonth weekOfMonth, DayOfWeek dayOfWeek)
	{
		if (weekOfMonth == WeekOfMonth.Last)
		{
			DateTime dateTime = new DateTime(year, month, DateTime.DaysInMonth(year, month));
			int num = (dayOfWeek - dateTime.DayOfWeek - 7) % 7;
			return dateTime.Day + num;
		}
		int num2 = (dayOfWeek - new DateTime(year, month, 1).DayOfWeek + 7) % 7;
		return (int)weekOfMonth * 7 + num2 + 1;
	}
}
