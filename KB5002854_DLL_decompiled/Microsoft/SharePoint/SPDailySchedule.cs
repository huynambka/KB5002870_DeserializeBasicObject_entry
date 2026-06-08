using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDailySchedule : SPSchedule
{
	private int m_lBeginHour;

	private int m_lEndHour;

	private int m_lBeginMin;

	private int m_lEndMin;

	private int m_lBeginSec;

	private int m_lEndSec;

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

	public int EndHour
	{
		get
		{
			return m_lEndHour;
		}
		set
		{
			if (value < 0 || value > 23)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_lEndHour = value;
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

	public int EndMinute
	{
		get
		{
			return m_lEndMin;
		}
		set
		{
			if (value < 0 || value > 59)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_lEndMin = value;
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

	public override string Description => SPResource.GetString("TimerJobDescDaily");

	internal bool IsFixed
	{
		get
		{
			if (base.WasFixed && m_lBeginHour == m_lEndHour && m_lBeginMin == m_lEndMin)
			{
				return m_lBeginSec == m_lEndSec;
			}
			return false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		string text = "daily ";
		if (IsFixed)
		{
			return text + string.Format(CultureInfo.InvariantCulture, "at {0}", new object[1] { FormatTime(bBegin: true) });
		}
		return text + string.Format(CultureInfo.InvariantCulture, "between {0} and {1}", new object[2]
		{
			FormatTime(bBegin: true),
			FormatTime(bBegin: false)
		});
	}

	public override DateTime NextOccurrence(DateTime dt)
	{
		DateTime dtRound = new DateTime(2004, 1, 1, m_lBeginHour, m_lBeginMin, m_lBeginSec);
		dt = RoundToHour(dt, dtRound);
		if (IsFixed)
		{
			return dt;
		}
		dtRound = new DateTime(2004, 1, 1, m_lEndHour, m_lEndMin, m_lEndSec);
		DateTime dtEnd = RoundToHour(dt, dtRound);
		return RandomizeOccurrence(dt, dtEnd);
	}

	internal string FormatTime(bool bBegin)
	{
		if (bBegin)
		{
			return FormatTime(m_lBeginHour, m_lBeginMin, m_lBeginSec);
		}
		return FormatTime(m_lEndHour, m_lEndMin, m_lEndSec);
	}

	internal static string FormatTime(int hour, int min, int sec)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:D2}:{1:D2}:{2:D2}", new object[3] { hour, min, sec });
	}
}
