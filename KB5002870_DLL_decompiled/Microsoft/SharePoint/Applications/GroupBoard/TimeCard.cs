using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class TimeCard : ITimeCard
{
	private SPList m_tcList;

	private ITimeCardSettings m_settings;

	private IHolidays m_holidays;

	private SPQuery m_query;

	private Dictionary<DateTime, SPItem> m_timeCardItems;

	private bool m_setup;

	public ITimeCardSettings Settings
	{
		get
		{
			return m_settings;
		}
		set
		{
			m_settings = value;
		}
	}

	private Dictionary<DateTime, SPItem> TimeCardItems
	{
		get
		{
			GroupBoardUtility.Assert(m_setup);
			return m_timeCardItems;
		}
	}

	public string Now => DateTime.Now.ToString("HH:mm", CultureInfo.CurrentCulture);

	public string DefaultBreakTime => Settings.RestTimeUnit;

	public string DefaultViewUrl => m_tcList.DefaultViewUrl;

	public TimeCard(SPList tcList, IHolidays holidays, ITimeCardSettings settings, SPQuery query)
	{
		m_query = query;
		m_tcList = tcList;
		m_holidays = holidays;
		m_settings = settings;
	}

	public bool ItemCreated(DateTime date)
	{
		return TimeCardItems.ContainsKey(date);
	}

	public SPItem GetItem(DateTime date)
	{
		if (ItemCreated(date))
		{
			return TimeCardItems[date];
		}
		return CreateItem(date);
	}

	public void Setup()
	{
		m_setup = true;
		m_timeCardItems = new Dictionary<DateTime, SPItem>();
		SPQuery query = m_query;
		SPListItemCollection items = m_tcList.GetItems(query);
		foreach (SPListItem item in items)
		{
			m_timeCardItems[(DateTime)item["Date"]] = item;
		}
	}

	public SPItem CreateItem(DateTime date)
	{
		SPItem sPItem = m_tcList.AddItem();
		sPItem["UserName"] = GroupBoardUtility.LogonUser;
		sPItem["Date"] = date;
		sPItem["DayOfWeek"] = date.ToString("ddd", CultureInfo.CurrentCulture.DateTimeFormat);
		sPItem["Break"] = Settings.RestTimeUnit;
		TimeCardItems[date] = sPItem;
		return sPItem;
	}

	public bool IsHoliday(DateTime date)
	{
		if (m_holidays.IsHoliday(date))
		{
			return true;
		}
		return Settings.IsNonWorkingDay((int)date.DayOfWeek);
	}

	public bool DoesUserHavePermission()
	{
		return m_tcList.DoesUserHavePermissions(SPBasePermissions.AddListItems | SPBasePermissions.EditListItems);
	}
}
