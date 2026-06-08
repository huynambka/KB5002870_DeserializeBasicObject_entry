using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal static class CalenadrItemSerializer
{
	internal static CalendarItemsData Serialize(IEnumerable<ISPCalendarItem> items, DateOptions dateOpt, bool time24)
	{
		CalendarItemsData result = default(CalendarItemsData);
		if (items == null)
		{
			return result;
		}
		Dictionary<string, int> dict = new Dictionary<string, int>();
		IEnumerable<object[]> source = items.Select((ISPCalendarItem item) => SerializeItem(item, dateOpt, time24, ref dict));
		result.Data = source.ToArray();
		result.Strings = new string[dict.Count];
		foreach (KeyValuePair<string, int> item in dict)
		{
			result.Strings[item.Value] = item.Key;
		}
		return result;
	}

	private static object[] SerializeItem(ISPCalendarItem ical, DateOptions dateOpt, bool time24, ref Dictionary<string, int> dict)
	{
		SimpleDate di = new SimpleDate(ical.StartDate.Year, ical.StartDate.Month, ical.StartDate.Day);
		SimpleDate di2 = new SimpleDate(ical.EndDate.Year, ical.EndDate.Month, ical.EndDate.Day);
		int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di);
		int num2 = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di2);
		string data = dateOpt.GetTimeStringFromPattern(ical.StartDate, time24).ToLowerInvariant();
		string data2 = dateOpt.GetTimeStringFromPattern(ical.EndDate, time24).ToLowerInvariant();
		string data3 = string.Empty;
		string data4 = string.Empty;
		if (dateOpt.CalendarType == SPCalendarType.Gregorian)
		{
			data3 = dateOpt.GetShortDateString(di);
			data4 = dateOpt.GetShortDateString(di2);
		}
		else
		{
			try
			{
				SPIntlCal.JulianDayToLocal(dateOpt.CalendarType, num, ref di, dateOpt.HijriAdjustment);
				data3 = dateOpt.GetShortDateString(di);
				SPIntlCal.JulianDayToLocal(dateOpt.CalendarType, num2, ref di2, dateOpt.HijriAdjustment);
				data4 = dateOpt.GetShortDateString(di2);
			}
			catch (ArgumentOutOfRangeException)
			{
			}
		}
		double totalMinutes = (ical.EndDate - ical.StartDate).TotalMinutes;
		int num3 = (int)((totalMinutes >= 2147483647.0) ? 2147483647.0 : totalMinutes);
		int hour = ical.StartDate.Hour;
		int minute = ical.StartDate.Minute;
		string text = ((ical is SPCalendarItem sPCalendarItem) ? sPCalendarItem.Permissions : string.Empty);
		return new object[17]
		{
			StringToIndex(SPHttpUtility.HtmlEncode(ical.ItemID ?? string.Empty), ref dict),
			StringToIndex(SPHttpUtility.HtmlEncode(ical.Title ?? string.Empty), ref dict),
			StringToIndex(SPHttpUtility.HtmlEncode(ical.Location ?? string.Empty), ref dict),
			num,
			num2,
			StringToIndex(data3, ref dict),
			StringToIndex(data4, ref dict),
			StringToIndex(data, ref dict),
			StringToIndex(data2, ref dict),
			hour,
			minute,
			num3,
			ical.IsAllDayEvent ? 1 : 0,
			ical.IsRecurrence ? 1 : 0,
			ical.IsRecurrenceException ? 1 : 0,
			StringToIndex(SPHttpUtility.HtmlEncode(ical.DisplayFormUrl ?? string.Empty), ref dict),
			StringToIndex(text ?? string.Empty, ref dict)
		};
	}

	private static int StringToIndex(string data, ref Dictionary<string, int> dict)
	{
		if (!dict.ContainsKey(data))
		{
			dict.Add(data, dict.Count);
		}
		return dict[data];
	}
}
