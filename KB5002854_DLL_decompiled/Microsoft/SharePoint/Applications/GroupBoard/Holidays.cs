using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class Holidays : IHolidays
{
	private IEnumerable m_HolidaysItems;

	private Dictionary<DateTime, SPItem> m_holidayDictionary;

	private IEnumerable<SPItem> HolidaysItems
	{
		get
		{
			foreach (SPItem holidaysItem in m_HolidaysItems)
			{
				yield return holidaysItem;
			}
		}
	}

	private Dictionary<DateTime, SPItem> HolidayDictionary
	{
		get
		{
			if (m_holidayDictionary == null)
			{
				m_holidayDictionary = new Dictionary<DateTime, SPItem>();
				foreach (SPItem holidaysItem in HolidaysItems)
				{
					try
					{
						DateTime key = HolidayDate(holidaysItem);
						if (!m_holidayDictionary.ContainsKey(key))
						{
							m_holidayDictionary[key] = holidaysItem;
						}
					}
					catch (FormatException)
					{
					}
					catch (InvalidCastException)
					{
					}
				}
			}
			return m_holidayDictionary;
		}
	}

	public Holidays(IEnumerable holidayItems)
	{
		m_HolidaysItems = holidayItems;
	}

	public static Holidays Create()
	{
		SPList holidaysList = GroupBoardUtility.GetHolidaysList();
		if (holidaysList == null)
		{
			return CreateNullHolidays();
		}
		return CreateWithListView(holidaysList, holidaysList.DefaultView);
	}

	internal static Holidays CreateNullHolidays()
	{
		return new Holidays(new SPItem[0]);
	}

	public static Holidays CreateWithViewId(string viewId)
	{
		SPList holidaysList = GroupBoardUtility.GetHolidaysList();
		if (holidaysList == null)
		{
			return CreateNullHolidays();
		}
		return CreateWithListViewId(holidaysList, viewId);
	}

	public static Holidays CreateWithViewId(SPListCollection lists, string viewId)
	{
		SPList sPList = TryGetHolidayList(lists);
		if (sPList == null)
		{
			return CreateNullHolidays();
		}
		return CreateWithListViewId(sPList, viewId);
	}

	private static Holidays CreateWithListViewId(SPList holidays, string viewId)
	{
		SPView sPView = holidays.TryGetView(new Guid(viewId));
		if (sPView == null)
		{
			return CreateNullHolidays();
		}
		return CreateWithListView(holidays, sPView);
	}

	public static SPList TryGetHolidayList(SPListCollection lists)
	{
		foreach (SPList list in lists)
		{
			if (list.BaseTemplate == SPListTemplateType.Holidays)
			{
				return list;
			}
		}
		return null;
	}

	public static Holidays CreateWithListView(SPList holidays, SPView filterView)
	{
		SPQuery query = new SPQuery(filterView);
		EnsureField(filterView, query, "Title");
		EnsureField(filterView, query, "V4HolidayDate");
		EnsureField(filterView, query, "Category");
		return new Holidays(holidays.GetItems(query));
	}

	private static void EnsureField(SPView filterView, SPQuery query, string fieldName)
	{
		if (!filterView.ViewFields.Exists(fieldName))
		{
			query.ViewFields = query.ViewFields + "<FieldRef Name=\"" + fieldName + "\"/>";
		}
	}

	private static DateTime HolidayDate(SPItem holiday)
	{
		return (DateTime)holiday["V4HolidayDate"];
	}

	public bool IsHoliday(DateTime dt)
	{
		return HolidayDictionary.ContainsKey(dt);
	}

	private static bool IsDayOfWeek(DateTime dt, DayOfWeek dow)
	{
		return dt.DayOfWeek == dow;
	}

	public static bool IsSunday(DateTime date)
	{
		return IsDayOfWeek(date, DayOfWeek.Sunday);
	}

	public static bool IsSaturday(DateTime date)
	{
		return IsDayOfWeek(date, DayOfWeek.Saturday);
	}

	public string HolidayName(DateTime dt)
	{
		if (HolidayDictionary.ContainsKey(dt))
		{
			SPItem sPItem = HolidayDictionary[dt];
			return SPHttpUtility.HtmlEncode(sPItem["Title"] as string);
		}
		return string.Empty;
	}

	public string AllHolidays(DateTime dt, string stDelimiter)
	{
		string text = string.Empty;
		foreach (SPItem holidaysItem in HolidaysItems)
		{
			try
			{
				if (HolidayDate(holidaysItem).Date == dt.Date)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += stDelimiter;
					}
					text += SPHttpUtility.HtmlEncode(holidaysItem["Title"] as string);
				}
			}
			catch (FormatException)
			{
			}
			catch (InvalidCastException)
			{
			}
		}
		return text;
	}

	public string AllHolidaysWithCategory(DateTime dt, string stDelimiter)
	{
		string text = string.Empty;
		foreach (SPItem holidaysItem in HolidaysItems)
		{
			try
			{
				if (HolidayDate(holidaysItem).Date == dt.Date)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += stDelimiter;
					}
					text += SPHttpUtility.HtmlEncode(holidaysItem["Title"] as string);
					text = text + " (" + SPHttpUtility.HtmlEncode(holidaysItem["Category"] as string) + ")";
				}
			}
			catch (FormatException)
			{
			}
			catch (InvalidCastException)
			{
			}
		}
		return text;
	}
}
