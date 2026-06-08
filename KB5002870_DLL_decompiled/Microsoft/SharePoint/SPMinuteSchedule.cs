using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMinuteSchedule : SPSchedule
{
	private int m_lMinuteInterval;

	private int m_lBeginSec;

	private int m_lEndSec;

	public int Interval
	{
		get
		{
			return m_lMinuteInterval;
		}
		set
		{
			if (value < 1 || value > 59)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_lMinuteInterval = value;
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

	public int EndSecond
	{
		get
		{
			return m_lEndSec;
		}
		set
		{
			if (value < 0 || value > 59)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_lEndSec = value;
		}
	}

	public override string Description => SPResource.GetString("TimerJobDescMinutes");

	internal bool IsFixed
	{
		get
		{
			if (base.WasFixed)
			{
				return m_lBeginSec == m_lEndSec;
			}
			return false;
		}
	}

	public SPMinuteSchedule()
	{
		m_lMinuteInterval = 5;
		m_lBeginSec = 0;
		m_lEndSec = 0;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		string text = string.Format(CultureInfo.InvariantCulture, "every {0} minutes", new object[1] { m_lMinuteInterval });
		if (IsFixed)
		{
			return text + string.Format(CultureInfo.InvariantCulture, " at {0}", new object[1] { m_lBeginSec });
		}
		return text + string.Format(CultureInfo.InvariantCulture, " between {0} and {1}", new object[2] { m_lBeginSec, m_lEndSec });
	}

	public override DateTime NextOccurrence(DateTime dt)
	{
		DateTime dtRound = new DateTime(2004, 1, 1, 0, m_lMinuteInterval, m_lBeginSec);
		dt = NextOccurrence(dt, dtRound);
		if (IsFixed)
		{
			return dt;
		}
		dtRound = new DateTime(2004, 1, 1, 0, m_lMinuteInterval, m_lEndSec);
		DateTime dtEnd = RoundToSecond(dt, dtRound);
		return RandomizeOccurrence(dt, dtEnd);
	}

	private DateTime NextOccurrence(DateTime dt, DateTime dtRound)
	{
		dt = RoundToSecond(dt, dtRound);
		int num = dt.Minute / dtRound.Minute * dtRound.Minute;
		if (num < dt.Minute)
		{
			num += dtRound.Minute;
			if (num > 60)
			{
				num = 60;
			}
		}
		return dt.AddMinutes(num - dt.Minute);
	}
}
