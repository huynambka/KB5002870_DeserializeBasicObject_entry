namespace Microsoft.Office.Access.Services;

internal struct SystemTime
{
	private ushort m_year;

	private ushort m_month;

	private ushort m_dayOfWeek;

	private ushort m_day;

	private ushort m_hour;

	private ushort m_minute;

	private ushort m_second;

	private ushort m_milliseconds;

	internal ushort Year
	{
		get
		{
			return m_year;
		}
		set
		{
			m_year = value;
		}
	}

	internal ushort Month
	{
		get
		{
			return m_month;
		}
		set
		{
			m_month = value;
		}
	}

	internal ushort DayOfWeek
	{
		get
		{
			return m_dayOfWeek;
		}
		set
		{
			m_dayOfWeek = value;
		}
	}

	internal ushort Day
	{
		get
		{
			return m_day;
		}
		set
		{
			m_day = value;
		}
	}

	internal ushort Hour
	{
		get
		{
			return m_hour;
		}
		set
		{
			m_hour = value;
		}
	}

	internal ushort Minute
	{
		get
		{
			return m_minute;
		}
		set
		{
			m_minute = value;
		}
	}

	internal ushort Second
	{
		get
		{
			return m_second;
		}
		set
		{
			m_second = value;
		}
	}

	internal ushort Milliseconds
	{
		get
		{
			return m_milliseconds;
		}
		set
		{
			m_milliseconds = value;
		}
	}

	internal SystemTime(ushort year, ushort month, ushort dayOfWeek, ushort day, ushort hour, ushort minute, ushort second, ushort milliseconds)
	{
		m_year = year;
		m_month = month;
		m_dayOfWeek = dayOfWeek;
		m_day = day;
		m_hour = hour;
		m_minute = minute;
		m_second = second;
		m_milliseconds = milliseconds;
	}
}
