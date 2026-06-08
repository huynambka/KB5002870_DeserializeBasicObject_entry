using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D78 RID: 3448
	internal static class CalenadrItemSerializer
	{
		// Token: 0x060094A0 RID: 38048 RVA: 0x003FC140 File Offset: 0x003FA340
		internal static CalendarItemsData Serialize(IEnumerable<ISPCalendarItem> items, DateOptions dateOpt, bool time24)
		{
			CalendarItemsData calendarItemsData = default(CalendarItemsData);
			if (items == null)
			{
				return calendarItemsData;
			}
			Dictionary<string, int> dict = new Dictionary<string, int>();
			IEnumerable<object[]> enumerable = items.Select<ISPCalendarItem, object[]>((ISPCalendarItem item) => CalenadrItemSerializer.SerializeItem(item, dateOpt, time24, ref dict));
			calendarItemsData.Data = enumerable.ToArray<object[]>();
			calendarItemsData.Strings = new string[dict.Count];
			foreach (KeyValuePair<string, int> keyValuePair in dict)
			{
				calendarItemsData.Strings[keyValuePair.Value] = keyValuePair.Key;
			}
			return calendarItemsData;
		}

		// Token: 0x060094A1 RID: 38049 RVA: 0x003FC208 File Offset: 0x003FA408
		private static object[] SerializeItem(ISPCalendarItem ical, DateOptions dateOpt, bool time24, ref Dictionary<string, int> dict)
		{
			SimpleDate simpleDate = new SimpleDate(ical.StartDate.Year, ical.StartDate.Month, ical.StartDate.Day);
			SimpleDate simpleDate2 = new SimpleDate(ical.EndDate.Year, ical.EndDate.Month, ical.EndDate.Day);
			int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
			int num2 = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate2);
			string text = dateOpt.GetTimeStringFromPattern(ical.StartDate, time24).ToLowerInvariant();
			string text2 = dateOpt.GetTimeStringFromPattern(ical.EndDate, time24).ToLowerInvariant();
			string text3 = string.Empty;
			string text4 = string.Empty;
			if (dateOpt.CalendarType == SPCalendarType.Gregorian)
			{
				text3 = dateOpt.GetShortDateString(simpleDate);
				text4 = dateOpt.GetShortDateString(simpleDate2);
			}
			else
			{
				try
				{
					SPIntlCal.JulianDayToLocal(dateOpt.CalendarType, num, ref simpleDate, dateOpt.HijriAdjustment);
					text3 = dateOpt.GetShortDateString(simpleDate);
					SPIntlCal.JulianDayToLocal(dateOpt.CalendarType, num2, ref simpleDate2, dateOpt.HijriAdjustment);
					text4 = dateOpt.GetShortDateString(simpleDate2);
				}
				catch (ArgumentOutOfRangeException)
				{
				}
			}
			double totalMinutes = (ical.EndDate - ical.StartDate).TotalMinutes;
			int num3 = (int)((totalMinutes >= 2147483647.0) ? 2147483647.0 : totalMinutes);
			int hour = ical.StartDate.Hour;
			int minute = ical.StartDate.Minute;
			SPCalendarItem spcalendarItem = ical as SPCalendarItem;
			string text5 = ((spcalendarItem != null) ? spcalendarItem.Permissions : string.Empty);
			return new object[]
			{
				CalenadrItemSerializer.StringToIndex(SPHttpUtility.HtmlEncode(ical.ItemID ?? string.Empty), ref dict),
				CalenadrItemSerializer.StringToIndex(SPHttpUtility.HtmlEncode(ical.Title ?? string.Empty), ref dict),
				CalenadrItemSerializer.StringToIndex(SPHttpUtility.HtmlEncode(ical.Location ?? string.Empty), ref dict),
				num,
				num2,
				CalenadrItemSerializer.StringToIndex(text3, ref dict),
				CalenadrItemSerializer.StringToIndex(text4, ref dict),
				CalenadrItemSerializer.StringToIndex(text, ref dict),
				CalenadrItemSerializer.StringToIndex(text2, ref dict),
				hour,
				minute,
				num3,
				ical.IsAllDayEvent ? 1 : 0,
				ical.IsRecurrence ? 1 : 0,
				ical.IsRecurrenceException ? 1 : 0,
				CalenadrItemSerializer.StringToIndex(SPHttpUtility.HtmlEncode(ical.DisplayFormUrl ?? string.Empty), ref dict),
				CalenadrItemSerializer.StringToIndex(text5 ?? string.Empty, ref dict)
			};
		}

		// Token: 0x060094A2 RID: 38050 RVA: 0x003FC524 File Offset: 0x003FA724
		private static int StringToIndex(string data, ref Dictionary<string, int> dict)
		{
			if (!dict.ContainsKey(data))
			{
				dict.Add(data, dict.Count);
			}
			return dict[data];
		}
	}
}
