using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class ConcreteSchedule : ISchedule
{
	private short m_calendarType;

	private int m_hijriAdjustment;

	private IHolidays m_holidays;

	private DateOptions m_dateOptions;

	private ISimpleDateConverter m_simpleDateConverter;

	private SPWeb m_web;

	private IDictionary<int, SPPrincipal> m_idOrganizationItemDictionary;

	public ISimpleDateConverter SimpleDateConverter
	{
		get
		{
			if (m_simpleDateConverter == null)
			{
				m_simpleDateConverter = new SimpleDateConverter((SPCalendarType)m_calendarType, m_hijriAdjustment);
			}
			return m_simpleDateConverter;
		}
		set
		{
			m_simpleDateConverter = value;
		}
	}

	public IHolidays Holidays
	{
		get
		{
			return m_holidays;
		}
		set
		{
			m_holidays = value;
		}
	}

	public SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				m_web = GroupBoardUtility.GetSharePointWeb();
			}
			return m_web;
		}
		set
		{
			m_web = value;
		}
	}

	public IDictionary<int, SPPrincipal> IdOrganizationItemDictionary
	{
		get
		{
			if (m_idOrganizationItemDictionary == null)
			{
				SPGroupCollection siteGroups = Web.SiteGroups;
				m_idOrganizationItemDictionary = new Dictionary<int, SPPrincipal>();
				foreach (SPGroup item in siteGroups)
				{
					m_idOrganizationItemDictionary[item.ID] = item;
				}
			}
			return m_idOrganizationItemDictionary;
		}
	}

	public ConcreteSchedule()
	{
	}

	public ConcreteSchedule(SPRegionalSettings region, IHolidays holidays, DateOptions dateOptions)
		: this(region.CalendarType, region.AdjustHijriDays, holidays, dateOptions)
	{
	}

	public ConcreteSchedule(short calType, int hijriAdjustment, IHolidays holidays, DateOptions dateOptions)
	{
		m_dateOptions = dateOptions;
		m_holidays = holidays;
		m_calendarType = calType;
		m_hijriAdjustment = hijriAdjustment;
	}

	public string[] ExpandGroupId(string[] ids)
	{
		List<string> list = new List<string>();
		foreach (string text in ids)
		{
			try
			{
				int num = Convert.ToInt32(text, CultureInfo.InvariantCulture);
				if (IsUser(num))
				{
					list.Add(text);
					continue;
				}
				string[] collection = GroupOneLevelMembers(num);
				list.AddRange(collection);
			}
			catch (ArgumentException)
			{
			}
		}
		return GroupBoardUtility.Unique(list.ToArray());
	}

	private bool IsUser(int id)
	{
		return !IdOrganizationItemDictionary.Keys.Contains(id);
	}

	private SPGroup GetOrganizationItem(int id)
	{
		return (SPGroup)IdOrganizationItemDictionary[id];
	}

	private string[] GroupOneLevelMembers(int orgId)
	{
		SPGroup organizationItem = GetOrganizationItem(orgId);
		List<string> list = new List<string>();
		foreach (SPUser user in organizationItem.Users)
		{
			list.Add(user.ID.ToString(CultureInfo.InvariantCulture));
		}
		return list.ToArray();
	}

	public DateTime NormalizeDate(SimpleDate sDate)
	{
		return SimpleDateConverter.ConvertSimpleDate(sDate);
	}

	private DateTime SimpleDateToSystemDate(SimpleDate sDate)
	{
		return NormalizeDate(sDate).Date;
	}

	public bool IsHoliday(SimpleDate date)
	{
		DateTime dt = SimpleDateToSystemDate(date);
		return Holidays.IsHoliday(dt);
	}

	public bool IsHoliday(DateTime date)
	{
		return Holidays.IsHoliday(date);
	}

	public string HolidayName(SimpleDate date)
	{
		DateTime dt = SimpleDateToSystemDate(date);
		return Holidays.HolidayName(dt);
	}

	public string AllHolidays(SimpleDate date, string stDelimiter)
	{
		DateTime dt = SimpleDateToSystemDate(date);
		return Holidays.AllHolidays(dt, stDelimiter);
	}

	public string AllHolidaysWithCategory(SimpleDate date, string stDelimiter)
	{
		DateTime dt = SimpleDateToSystemDate(date);
		return Holidays.AllHolidaysWithCategory(dt, stDelimiter);
	}

	private bool IsDayOfWeek(SimpleDate date, DayOfWeek dow)
	{
		return SimpleDateToSystemDate(date).DayOfWeek == dow;
	}

	public bool IsSunday(SimpleDate date)
	{
		return IsDayOfWeek(date, DayOfWeek.Sunday);
	}

	public bool IsSaturday(SimpleDate date)
	{
		return IsDayOfWeek(date, DayOfWeek.Saturday);
	}

	public void DataBind(SPCalendarItemContainer container, bool time24)
	{
		ISPCalendarItem iSPCalendarItem = container.DataItem as ISPCalendarItem;
		container.DateTimeString = m_dateOptions.GetTimeString(time24, iSPCalendarItem.StartDate, iSPCalendarItem.EndDate, SPResource.GetString("SRItemDateFormat"));
		container.DataBind();
	}
}
