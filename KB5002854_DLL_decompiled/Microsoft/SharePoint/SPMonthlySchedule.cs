using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMonthlySchedule : SPDailySchedule
{
	private int m_lBeginDay;

	private int m_lEndDay;

	public int BeginDay
	{
		get
		{
			return m_lBeginDay;
		}
		set
		{
			if (value < 1 || value > 31)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_lBeginDay = value;
		}
	}

	public int EndDay
	{
		get
		{
			return m_lEndDay;
		}
		set
		{
			if (value < 1 || value > 31)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_lEndDay = value;
		}
	}

	public override string Description => SPResource.GetString("TimerJobDescMonthly");

	internal new bool IsFixed
	{
		get
		{
			if (base.WasFixed && m_lBeginDay == m_lEndDay)
			{
				return base.IsFixed;
			}
			return false;
		}
	}

	public SPMonthlySchedule()
	{
		m_lBeginDay = 1;
		m_lEndDay = 1;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		string text = "monthly ";
		if (IsFixed)
		{
			return text + string.Format(CultureInfo.InvariantCulture, "at {0}", new object[1] { FormatDay(bBegin: true) });
		}
		return text + string.Format(CultureInfo.InvariantCulture, "between {0} and {1}", new object[2]
		{
			FormatDay(bBegin: true),
			FormatDay(bBegin: false)
		});
	}

	public override DateTime NextOccurrence(DateTime dt)
	{
		DateTime dtRound = new DateTime(2004, 1, m_lBeginDay, base.BeginHour, base.BeginMinute, base.BeginSecond);
		dt = RoundToDay(dt, dtRound);
		if (IsFixed)
		{
			return dt;
		}
		dtRound = new DateTime(2004, 1, m_lEndDay, base.EndHour, base.EndMinute, base.EndSecond);
		DateTime dtEnd = RoundToDay(dt, dtRound);
		return RandomizeOccurrence(dt, dtEnd);
	}

	internal string FormatDay(bool bBegin)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
		{
			bBegin ? m_lBeginDay : m_lEndDay,
			FormatTime(bBegin)
		});
	}
}
