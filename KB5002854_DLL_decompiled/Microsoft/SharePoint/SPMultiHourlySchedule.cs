using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPMultiHourlySchedule : SPSchedule
{
	private const int BeginMinute = 0;

	private const int EndMinute = 59;

	private int m_lHourlyInterval;

	public int Interval
	{
		get
		{
			return m_lHourlyInterval;
		}
		set
		{
			if (value < 1 || value > 23)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_lHourlyInterval = value;
		}
	}

	public override string Description => "Multi-Hourly";

	public SPMultiHourlySchedule()
	{
		m_lHourlyInterval = 2;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "every {0} hours", new object[1] { m_lHourlyInterval });
	}

	public override DateTime NextOccurrence(DateTime dt)
	{
		DateTime dtRound = new DateTime(2004, 1, 1, m_lHourlyInterval, 0, 0);
		dt = NextOccurrence(dt, dtRound);
		dtRound = new DateTime(2004, 1, 1, m_lHourlyInterval, 59, 0);
		DateTime dtEnd = RoundToMinute(dt, dtRound);
		return RandomizeOccurrence(dt, dtEnd);
	}

	private DateTime NextOccurrence(DateTime dt, DateTime dtRound)
	{
		dt = RoundToMinute(dt, dtRound);
		int num = dt.Hour / dtRound.Hour * dtRound.Hour;
		if (num < dt.Hour)
		{
			num += dtRound.Hour;
			if (num > 24)
			{
				num = 24;
			}
		}
		return dt.AddHours(num - dt.Hour);
	}
}
