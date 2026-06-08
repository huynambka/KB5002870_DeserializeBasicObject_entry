namespace Microsoft.SharePoint;

public struct SPSystemTime
{
	private ushort m_iYear;

	private ushort m_iMonth;

	private ushort m_iDayOfWeek;

	private ushort m_iDay;

	private ushort m_iHour;

	private ushort m_iMinute;

	private ushort m_iSecond;

	private ushort m_iMilliseconds;

	public ushort Year
	{
		get
		{
			return m_iYear;
		}
		set
		{
			m_iYear = value;
		}
	}

	public ushort Month
	{
		get
		{
			return m_iMonth;
		}
		set
		{
			m_iMonth = value;
		}
	}

	public ushort DayOfWeek
	{
		get
		{
			return m_iDayOfWeek;
		}
		set
		{
			m_iDayOfWeek = value;
		}
	}

	public ushort Day
	{
		get
		{
			return m_iDay;
		}
		set
		{
			m_iDay = value;
		}
	}

	public ushort Hour
	{
		get
		{
			return m_iHour;
		}
		set
		{
			m_iHour = value;
		}
	}

	public ushort Minute
	{
		get
		{
			return m_iMinute;
		}
		set
		{
			m_iMinute = value;
		}
	}

	public ushort Second
	{
		get
		{
			return m_iSecond;
		}
		set
		{
			m_iSecond = value;
		}
	}

	public ushort Milliseconds
	{
		get
		{
			return m_iMilliseconds;
		}
		set
		{
			m_iMilliseconds = value;
		}
	}

	public SPSystemTime(ushort iYear, ushort iMonth, ushort iDayOfWeek, ushort iDay, ushort iHour, ushort iMinute, ushort iSecond, ushort iMilliseconds)
	{
		m_iYear = iYear;
		m_iMonth = iMonth;
		m_iDayOfWeek = iDayOfWeek;
		m_iDay = iDay;
		m_iHour = iHour;
		m_iMinute = iMinute;
		m_iSecond = iSecond;
		m_iMilliseconds = iMilliseconds;
	}
}
