using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPCalendarItem : ISPCalendarItem, IComparable
{
	private int m_calendarType = 1;

	private DateTime m_startDate = DateTime.UtcNow;

	private DateTime m_endDate = DateTime.UtcNow;

	private bool m_bEndDate = true;

	private bool m_bAllDayEvent;

	private bool m_bRecurrence;

	private bool m_bRecurrenceException;

	private string m_title = string.Empty;

	private string m_itemID = string.Empty;

	private string m_desc = string.Empty;

	private string m_location = string.Empty;

	private string m_workspaceLink = string.Empty;

	private string m_dispFormUrl = string.Empty;

	private string m_direction = string.Empty;

	private string m_bgcolor = "ms-cal-defaultbgcolor";

	public string BackgroundColorClassName
	{
		get
		{
			return m_bgcolor;
		}
		set
		{
			m_bgcolor = value;
		}
	}

	public int CalendarType
	{
		get
		{
			return m_calendarType;
		}
		set
		{
			m_calendarType = value;
		}
	}

	public DateTime StartDate
	{
		get
		{
			return m_startDate;
		}
		set
		{
			m_startDate = value;
		}
	}

	public DateTime EndDate
	{
		get
		{
			return m_endDate;
		}
		set
		{
			m_endDate = value;
		}
	}

	public bool hasEndDate
	{
		get
		{
			return m_bEndDate;
		}
		set
		{
			m_bEndDate = value;
		}
	}

	public bool IsAllDayEvent
	{
		get
		{
			return m_bAllDayEvent;
		}
		set
		{
			m_bAllDayEvent = value;
		}
	}

	public bool IsRecurrence
	{
		get
		{
			return m_bRecurrence;
		}
		set
		{
			m_bRecurrence = value;
		}
	}

	public bool IsRecurrenceException
	{
		get
		{
			return m_bRecurrenceException;
		}
		set
		{
			m_bRecurrenceException = value;
		}
	}

	public string Title
	{
		get
		{
			if (!string.IsNullOrEmpty(m_title))
			{
				return m_title;
			}
			return SPResource.GetString("NoTitle");
		}
		set
		{
			m_title = value;
		}
	}

	public string ItemID
	{
		get
		{
			return m_itemID;
		}
		set
		{
			m_itemID = value;
		}
	}

	public string Location
	{
		get
		{
			return m_location;
		}
		set
		{
			m_location = value;
		}
	}

	public string Description
	{
		get
		{
			return m_desc;
		}
		set
		{
			m_desc = value;
		}
	}

	public string WorkSpaceLink
	{
		get
		{
			return m_workspaceLink;
		}
		set
		{
			m_workspaceLink = SPHttpUtility.UrlPathEncodeEx(value, allowHashParameter: true);
		}
	}

	public string DisplayFormUrl
	{
		get
		{
			return m_dispFormUrl;
		}
		set
		{
			if (SPUrlUtility.IsUrlRelative(value))
			{
				m_dispFormUrl = SPHttpUtility.UrlPathEncodeEx(value, allowHashParameter: true);
				return;
			}
			throw new ArgumentException(SPResource.GetString("UrlIsNotSafe"));
		}
	}

	public string Direction
	{
		get
		{
			return m_direction;
		}
		set
		{
			m_direction = value;
		}
	}

	internal string Permissions { get; set; }

	public SPCalendarItem()
	{
	}

	public SPCalendarItem(int calendarType, DateTime startDate, DateTime endDate, bool hasEndDate, bool bAllDayEvent, string title, string itemID, string desc, string location, bool bRecurrence, bool bRecurrenceExc, string workspaceLink, string dispFormUrl, string direction)
	{
		m_calendarType = calendarType;
		m_startDate = startDate;
		m_endDate = endDate;
		m_bEndDate = hasEndDate;
		m_bAllDayEvent = bAllDayEvent;
		m_title = title;
		m_itemID = itemID;
		m_desc = desc;
		m_location = location;
		m_bRecurrence = bRecurrence;
		m_bRecurrenceException = bRecurrenceExc;
		m_workspaceLink = SPHttpUtility.UrlPathEncodeEx(workspaceLink, allowHashParameter: true);
		if (dispFormUrl != null && SPUrlUtility.IsUrlRelative(dispFormUrl))
		{
			m_dispFormUrl = SPHttpUtility.UrlPathEncodeEx(dispFormUrl, allowHashParameter: true);
		}
		m_direction = direction;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public int CompareTo(object obj)
	{
		SPCalendarItem sPCalendarItem = (SPCalendarItem)obj;
		if (sPCalendarItem != null)
		{
			if (StartDate > sPCalendarItem.StartDate)
			{
				return 1;
			}
			if (StartDate == sPCalendarItem.StartDate)
			{
				return 0;
			}
			return -1;
		}
		throw new ArgumentException("object is not a SPCalendarItem");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		if (!(obj is SPCalendarItem))
		{
			return false;
		}
		return CompareTo(obj) == 0;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return StartDate.Year + StartDate.Month + StartDate.Day;
	}

	public static bool operator <(SPCalendarItem obj1, SPCalendarItem obj2)
	{
		if (obj1 == null)
		{
			throw new ArgumentException(SPResource.GetString("SPCalendarItemExceptionText"));
		}
		return obj1.CompareTo(obj2) < 0;
	}

	public static bool operator >(SPCalendarItem obj1, SPCalendarItem obj2)
	{
		if (obj1 == null)
		{
			throw new ArgumentException(SPResource.GetString("SPCalendarItemExceptionText"));
		}
		return obj1.CompareTo(obj2) > 0;
	}

	public static bool operator ==(SPCalendarItem obj1, SPCalendarItem obj2)
	{
		if (obj1 == null)
		{
			throw new ArgumentException(SPResource.GetString("SPCalendarItemExceptionText"));
		}
		return obj1.CompareTo(obj2) == 0;
	}

	public static bool operator !=(SPCalendarItem obj1, SPCalendarItem obj2)
	{
		if (obj1 == null)
		{
			throw new ArgumentException(SPResource.GetString("SPCalendarItemExceptionText"));
		}
		return obj1.CompareTo(obj2) != 0;
	}
}
