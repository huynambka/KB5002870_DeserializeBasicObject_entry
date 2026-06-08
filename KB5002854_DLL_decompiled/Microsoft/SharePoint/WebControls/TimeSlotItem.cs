namespace Microsoft.SharePoint.WebControls;

public struct TimeSlotItem
{
	private SPCalendarItemContainer m_CalendarItem;

	private int m_ColSpan;

	private int m_RowSpan;

	private int m_hashValue;

	public SPCalendarItemContainer CalendarItem
	{
		get
		{
			return m_CalendarItem;
		}
		set
		{
			m_CalendarItem = value;
		}
	}

	public int ColumnSpan
	{
		get
		{
			return m_ColSpan;
		}
		set
		{
			m_ColSpan = value;
		}
	}

	public int RowSpan
	{
		get
		{
			return m_RowSpan;
		}
		set
		{
			m_RowSpan = value;
		}
	}

	public TimeSlotItem(int rowSpan, int colSpan, SPCalendarItemContainer calendarItem)
	{
		m_RowSpan = rowSpan;
		m_ColSpan = colSpan;
		m_CalendarItem = calendarItem;
		m_hashValue = m_RowSpan + m_ColSpan;
	}

	public override int GetHashCode()
	{
		return m_hashValue;
	}

	public override bool Equals(object o)
	{
		TimeSlotItem timeSlotItem = (TimeSlotItem)o;
		if (RowSpan == timeSlotItem.RowSpan && ColumnSpan == timeSlotItem.ColumnSpan)
		{
			return CalendarItem == timeSlotItem.CalendarItem;
		}
		return false;
	}

	public static bool operator ==(TimeSlotItem di0, TimeSlotItem di)
	{
		return di0.Equals(di);
	}

	public static bool operator !=(TimeSlotItem di0, TimeSlotItem di)
	{
		return !(di0 == di);
	}
}
