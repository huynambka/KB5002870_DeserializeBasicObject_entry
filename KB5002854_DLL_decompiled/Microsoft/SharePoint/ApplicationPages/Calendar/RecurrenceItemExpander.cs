using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal static class RecurrenceItemExpander
{
	private const int MaxExpand = 999;

	internal static IEnumerable<SPItem> Expand(IEnumerable<SPItem> items, IEnumerable<int> excludeExceptionIds, DateTime rangeBegin, DateTime rangeEnd, string beginFieldName, string endFieldName, SPTimeZone timeZone)
	{
		List<SPItem> list = new List<SPItem>();
		Dictionary<int, SPItem> dictionary = new Dictionary<int, SPItem>();
		Dictionary<int, IList<SPItem>> dictionary2 = new Dictionary<int, IList<SPItem>>();
		foreach (SPItem item in items)
		{
			if (SafeFieldAccessor.GetBoolFieldValue(item, "fRecurrence") && GetEventType(item) == 1)
			{
				int integerFieldValue = SafeFieldAccessor.GetIntegerFieldValue(item, "ID");
				if (!dictionary2.ContainsKey(integerFieldValue))
				{
					dictionary2.Add(integerFieldValue, new List<SPItem>());
					dictionary.Add(integerFieldValue, item);
				}
			}
		}
		foreach (SPItem item2 in items)
		{
			int masterId = GetMasterId(item2);
			if (masterId == item2.ID)
			{
				continue;
			}
			if (!dictionary.ContainsKey(masterId))
			{
				switch (GetEventType(item2))
				{
				case 4:
				{
					SPItem sPItem = item2;
					if (item2 is SPListItem sPListItem)
					{
						sPItem = new ExpandedCalendarItem(sPListItem);
						sPItem["ID"] = sPListItem.RecurrenceID;
					}
					list.Add(sPItem);
					break;
				}
				default:
					list.Add(item2);
					break;
				case 3:
					break;
				}
			}
			else
			{
				dictionary2[masterId].Add(item2);
			}
		}
		foreach (int key in dictionary.Keys)
		{
			IList<SPItem> list2 = ExpandSeriesItem(dictionary[key], beginFieldName, endFieldName, rangeBegin, rangeEnd, timeZone);
			if (list2 != null)
			{
				ApplyRelatedItems(dictionary[key], list2, dictionary2[key], excludeExceptionIds, beginFieldName, endFieldName, timeZone);
				list.AddRange(list2);
			}
		}
		return list;
	}

	private static IList<SPItem> ExpandSeriesItem(SPItem masterItem, string beginFieldName, string endFieldName, DateTime localTimeRangeBegin, DateTime localTimeRangeEnd, SPTimeZone localTZ)
	{
		string stringFieldValue = SafeFieldAccessor.GetStringFieldValue(masterItem, "RecurrenceData");
		RecurrenceRule recurrenceRule;
		try
		{
			recurrenceRule = new RecurrenceRule(stringFieldValue);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3253330u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Bad XML in calendar recurrence: {0}: {1}", ex.Message, stringFieldValue);
			return null;
		}
		bool boolFieldValue = SafeFieldAccessor.GetBoolFieldValue(masterItem, "fAllDayEvent");
		SPTimeZone timeZone = GetTimeZone(masterItem, localTZ);
		DateTime dateTimeFieldValue = SafeFieldAccessor.GetDateTimeFieldValue(masterItem, beginFieldName);
		DateTime dateTimeFieldValue2 = SafeFieldAccessor.GetDateTimeFieldValue(masterItem, endFieldName);
		RecurrenceTimeZoneConverter recurrenceTimeZoneConverter = new RecurrenceTimeZoneConverter(timeZone, localTZ, dateTimeFieldValue, dateTimeFieldValue2);
		DateTime dateTime;
		DateTime dateTime2;
		if (boolFieldValue)
		{
			dateTime = dateTimeFieldValue;
			dateTime2 = dateTimeFieldValue2;
		}
		else
		{
			dateTime = recurrenceTimeZoneConverter.ToOriginal(dateTimeFieldValue);
			dateTime2 = recurrenceTimeZoneConverter.ToOriginal(dateTimeFieldValue2);
		}
		TimeSpan timeSpan = CalculateItemLength(dateTime, dateTime2);
		DateTime rangeBegin = recurrenceTimeZoneConverter.ToOriginal(localTimeRangeBegin);
		DateTime rangeEnd = recurrenceTimeZoneConverter.ToOriginal(localTimeRangeEnd);
		if (boolFieldValue)
		{
			rangeBegin = localTimeRangeBegin;
			rangeEnd = localTimeRangeEnd;
		}
		if ((new DateTime(dateTimeFieldValue.Ticks) + timeSpan).Day != dateTimeFieldValue.Day)
		{
			rangeBegin = rangeBegin.AddDays(-1.0);
		}
		rangeBegin = ComputeExpandBegin(rangeBegin, dateTime, recurrenceRule);
		rangeEnd = ComputeExpandEnd(rangeEnd, dateTime, dateTime2, recurrenceRule, timeZone);
		List<SPItem> list = new List<SPItem>();
		DateTime dateTime3 = rangeBegin.Date;
		while (true)
		{
			DateTime dateTime4 = ComputeTargetBegin(dateTime3, dateTime, recurrenceRule);
			DateTime dateTime5 = ComputeTargetEnd(dateTime4, timeSpan);
			bool flag = (dateTime5 - dateTime4).Ticks == 0;
			if (rangeEnd < dateTime4 || (rangeEnd == dateTime4 && !flag) || 999 <= list.Count)
			{
				break;
			}
			if (recurrenceRule.Type == RecurrenceRule.RecurrenceType.Daily && recurrenceRule.IsWeekday && (dateTime4.DayOfWeek == DayOfWeek.Saturday || dateTime4.DayOfWeek == DayOfWeek.Sunday))
			{
				dateTime3 = IncrementDate(dateTime3, recurrenceRule);
				continue;
			}
			if (recurrenceRule.Type == RecurrenceRule.RecurrenceType.Weekly && !recurrenceRule.DaysOfWeek.Contains(dateTime4.DayOfWeek))
			{
				dateTime3 = IncrementDate(dateTime3, recurrenceRule);
				continue;
			}
			ExpandedCalendarItem expandedCalendarItem = null;
			if (rangeBegin < dateTime5 || (rangeBegin == dateTime5 && timeSpan.Ticks == 0))
			{
				expandedCalendarItem = new ExpandedCalendarItem(masterItem);
				if (boolFieldValue)
				{
					expandedCalendarItem[beginFieldName] = dateTime4;
					expandedCalendarItem[endFieldName] = dateTime5;
				}
				else
				{
					expandedCalendarItem[beginFieldName] = recurrenceTimeZoneConverter.ToLocal(dateTime4);
					expandedCalendarItem[endFieldName] = recurrenceTimeZoneConverter.ToLocal(dateTime5);
				}
				int integerFieldValue = SafeFieldAccessor.GetIntegerFieldValue(masterItem, "ID");
				string value = GenerateRecurrenceItemId(integerFieldValue, (DateTime)expandedCalendarItem[beginFieldName], localTZ, boolFieldValue);
				expandedCalendarItem["ID"] = value;
				if (999 > list.Count)
				{
					list.Add(expandedCalendarItem);
				}
			}
			dateTime3 = IncrementDate(dateTime3, recurrenceRule);
		}
		return list;
	}

	private static TimeSpan CalculateItemLength(DateTime itemBegin, DateTime itemEnd)
	{
		DateTime dateTime = new DateTime(itemBegin.Ticks);
		DateTime dateTime2 = dateTime.Date.AddHours(itemEnd.Hour).AddMinutes(itemEnd.Minute);
		int num = itemBegin.Hour * 60 + itemBegin.Minute;
		int num2 = itemEnd.Hour * 60 + itemEnd.Minute;
		if (num > num2)
		{
			dateTime2 = dateTime2.AddDays(1.0);
		}
		return dateTime2 - dateTime;
	}

	private static DateTime IncrementDate(DateTime dt, RecurrenceRule rule)
	{
		DateTime result = dt;
		if (rule.Type == RecurrenceRule.RecurrenceType.Daily)
		{
			result = dt.AddDays(rule.Frequency);
		}
		else if (rule.Type == RecurrenceRule.RecurrenceType.Weekly)
		{
			int num = Enum.GetNames(typeof(DayOfWeek)).Count();
			result = dt.AddDays(1.0);
			if (result.DayOfWeek == rule.FirstDayOfWeek && rule.Frequency > 1)
			{
				result = result.AddDays(num * (rule.Frequency - 1));
			}
		}
		else if (rule.Type == RecurrenceRule.RecurrenceType.Monthly || rule.Type == RecurrenceRule.RecurrenceType.MonthlyByDay)
		{
			result = dt.AddMonths(rule.Frequency);
		}
		else if (rule.Type == RecurrenceRule.RecurrenceType.Yearly || rule.Type == RecurrenceRule.RecurrenceType.YearlyByDay)
		{
			result = dt.AddYears(rule.Frequency);
		}
		return result;
	}

	private static void ApplyRelatedItems(SPItem masterItem, IList<SPItem> expanded, IEnumerable<SPItem> related, IEnumerable<int> excludeExceptionIds, string beginFieldName, string endFieldName, SPTimeZone localTimeZone)
	{
		foreach (SPItem item in related)
		{
			int integerFieldValue = SafeFieldAccessor.GetIntegerFieldValue(masterItem, "ID");
			DateTime dateTimeFieldValue = SafeFieldAccessor.GetDateTimeFieldValue(item, "RecurrenceID");
			string id = GenerateRecurrenceItemId(integerFieldValue, dateTimeFieldValue, localTimeZone, isAllDay: false);
			SPItem sPItem = FindItemById(expanded, id);
			if (sPItem != null)
			{
				expanded.Remove(sPItem);
			}
			int eventType = GetEventType(item);
			if (eventType != 4 || (excludeExceptionIds != null && excludeExceptionIds.Contains(item.ID)))
			{
				continue;
			}
			DateTime dateTimeFieldValue2 = SafeFieldAccessor.GetDateTimeFieldValue(item, beginFieldName);
			DateTime dateTimeFieldValue3 = SafeFieldAccessor.GetDateTimeFieldValue(item, endFieldName);
			sPItem = FindItemByBeginEnd(expanded, beginFieldName, endFieldName, dateTimeFieldValue2, dateTimeFieldValue3);
			if (sPItem != null)
			{
				if (GetEventType(sPItem) == 4)
				{
					continue;
				}
				expanded.Remove(sPItem);
			}
			SPItem sPItem2 = new ExpandedCalendarItem(item);
			string value = GenerateExceptionItemId(item.ID, integerFieldValue, eventType);
			sPItem2["ID"] = value;
			expanded.Add(sPItem2);
		}
	}

	private static DateTime ComputeExpandBegin(DateTime rangeBegin, DateTime orgTimeItemBegin, RecurrenceRule rule)
	{
		DateTime dateTime = new DateTime(orgTimeItemBegin.Ticks);
		if (rangeBegin <= dateTime)
		{
			return new DateTime(dateTime.Ticks);
		}
		DateTime result = default(DateTime);
		switch (rule.Type)
		{
		case RecurrenceRule.RecurrenceType.Daily:
			return ComputeExpandBeginDaily(rangeBegin, dateTime, rule);
		case RecurrenceRule.RecurrenceType.Weekly:
			return ComputeExpandBeginWeekly(rangeBegin, dateTime, rule);
		case RecurrenceRule.RecurrenceType.Monthly:
		case RecurrenceRule.RecurrenceType.MonthlyByDay:
			return ComputeExtractBeginMonthly(rangeBegin, dateTime, rule);
		case RecurrenceRule.RecurrenceType.Yearly:
		case RecurrenceRule.RecurrenceType.YearlyByDay:
			return ComputeExtractBeginYearly(rangeBegin, dateTime, rule);
		default:
			return result;
		}
	}

	private static DateTime ComputeExpandBeginDaily(DateTime rangeBegin, DateTime itemBegin, RecurrenceRule rule)
	{
		int num = ComupteSpanDays(rangeBegin, itemBegin);
		if (num % rule.Frequency == 0)
		{
			return new DateTime(rangeBegin.Ticks);
		}
		int num2 = rule.Frequency - num % rule.Frequency;
		return rangeBegin.AddDays(num2);
	}

	private static DateTime ComputeExpandBeginWeekly(DateTime rangeBegin, DateTime itemBegin, RecurrenceRule rule)
	{
		int num = Enum.GetNames(typeof(DayOfWeek)).Length;
		while (!rule.DaysOfWeek.Contains(itemBegin.DayOfWeek))
		{
			itemBegin = itemBegin.AddDays(1.0);
			if (itemBegin.DayOfWeek == rule.FirstDayOfWeek && rule.Frequency > 1)
			{
				itemBegin = itemBegin.AddDays(num * (rule.Frequency - 1));
			}
		}
		if (rangeBegin <= itemBegin)
		{
			return new DateTime(itemBegin.Ticks);
		}
		DateTime dateTime = new DateTime(itemBegin.Ticks);
		while (dateTime < rangeBegin || !rule.DaysOfWeek.Contains(dateTime.DayOfWeek))
		{
			dateTime = dateTime.AddDays(1.0);
			if (dateTime.DayOfWeek == rule.FirstDayOfWeek && rule.Frequency > 1)
			{
				dateTime = dateTime.AddDays(num * (rule.Frequency - 1));
			}
		}
		return dateTime;
	}

	private static DateTime ComputeExtractBeginMonthly(DateTime rangeBegin, DateTime itemBegin, RecurrenceRule rule)
	{
		int num = ComputeSpanMonths(itemBegin, rangeBegin);
		DateTime dt;
		if (num % rule.Frequency == 0)
		{
			dt = new DateTime(rangeBegin.Ticks);
		}
		else
		{
			int months = rule.Frequency - num % rule.Frequency;
			dt = rangeBegin.AddMonths(months);
		}
		dt = ComputeTargetDateOfMonth(dt, rule).Date.AddHours(itemBegin.Hour).AddMinutes(itemBegin.Minute);
		if (dt < rangeBegin)
		{
			dt = dt.AddMonths(rule.Frequency);
			dt = ComputeTargetDateOfMonth(dt, rule);
		}
		return dt;
	}

	private static DateTime ComputeExtractBeginYearly(DateTime rangeBegin, DateTime itemBegin, RecurrenceRule rule)
	{
		int num = Math.Abs(itemBegin.Year - rangeBegin.Year);
		DateTime dateTime = ((num % rule.Frequency != 0) ? rangeBegin.AddYears(rule.Frequency - num % rule.Frequency) : new DateTime(rangeBegin.Ticks));
		if (rule.Type == RecurrenceRule.RecurrenceType.Yearly)
		{
			dateTime = GetValidDate(dateTime.Year, rule.Month, rule.Day).Date.AddHours(itemBegin.Hour).AddMinutes(itemBegin.Minute);
			if (dateTime < rangeBegin)
			{
				dateTime = dateTime.AddYears(rule.Frequency);
			}
		}
		else if (rule.Type == RecurrenceRule.RecurrenceType.YearlyByDay)
		{
			dateTime = GetValidDate(dateTime.Year, rule.Month, 1);
			dateTime = ComputeTargetDateOfMonth(dateTime, rule).Date.AddHours(itemBegin.Hour).AddMinutes(itemBegin.Minute);
			if (dateTime < rangeBegin)
			{
				dateTime = GetValidDate(dateTime.Year + 1, rule.Month, 1);
				dateTime = ComputeTargetDateOfMonth(dateTime, rule);
			}
		}
		return dateTime;
	}

	private static DateTime ComputeExpandEnd(DateTime rangeEnd, DateTime orgTimeItemBegin, DateTime orgTimeItemEnd, RecurrenceRule rule, SPTimeZone orgTZ)
	{
		DateTime dateTime = new DateTime(orgTimeItemBegin.Ticks);
		DateTime dateTime2 = new DateTime(orgTimeItemEnd.Ticks);
		if (rule.HasWindowEnd)
		{
			dateTime2 = orgTZ.UTCToLocalTime(rule.WindowEnd).Date.AddDays(1.0);
		}
		DateTime result = ((!(dateTime2 < rangeEnd)) ? new DateTime(rangeEnd.Ticks) : new DateTime(dateTime2.Ticks));
		int num = rule.RepeatInstances;
		if ((num == 0 && !rule.HasWindowEnd) || num > 999)
		{
			num = 999;
		}
		if (num > 0)
		{
			int num2 = 0;
			DateTime dateTime3 = dateTime.Date;
			while (dateTime3 < rangeEnd)
			{
				DateTime dateTime4 = ComputeTargetBegin(dateTime3, orgTimeItemBegin, rule);
				if (rule.Type == RecurrenceRule.RecurrenceType.Daily && rule.IsWeekday && (dateTime4.DayOfWeek == DayOfWeek.Saturday || dateTime4.DayOfWeek == DayOfWeek.Sunday))
				{
					dateTime3 = IncrementDate(dateTime3, rule);
					continue;
				}
				if (rule.Type == RecurrenceRule.RecurrenceType.Weekly && !rule.DaysOfWeek.Contains(dateTime4.DayOfWeek))
				{
					dateTime3 = IncrementDate(dateTime3, rule);
					continue;
				}
				if (dateTime4 >= dateTime)
				{
					num2++;
					if (num2 == num)
					{
						return dateTime4.AddDays(1.0).Date;
					}
				}
				dateTime3 = IncrementDate(dateTime3, rule);
			}
		}
		return result;
	}

	private static DateTime ComputeTargetBegin(DateTime date, DateTime orgTimeBegin, RecurrenceRule rule)
	{
		DateTime result = default(DateTime);
		if (rule.Type == RecurrenceRule.RecurrenceType.Daily || rule.Type == RecurrenceRule.RecurrenceType.Weekly)
		{
			return date.AddHours(orgTimeBegin.Hour).AddMinutes(orgTimeBegin.Minute);
		}
		if (rule.Type == RecurrenceRule.RecurrenceType.Monthly || rule.Type == RecurrenceRule.RecurrenceType.MonthlyByDay)
		{
			return ComputeTargetDateOfMonth(date, rule).AddHours(orgTimeBegin.Hour).AddMinutes(orgTimeBegin.Minute);
		}
		if (rule.Type == RecurrenceRule.RecurrenceType.Yearly || rule.Type == RecurrenceRule.RecurrenceType.YearlyByDay)
		{
			result = GetValidDate(date.Year, rule.Month, 1);
			return ComputeTargetDateOfMonth(result, rule).AddHours(orgTimeBegin.Hour).AddMinutes(orgTimeBegin.Minute);
		}
		return result;
	}

	private static DateTime ComputeTargetEnd(DateTime itemBegin, TimeSpan itemLength)
	{
		return itemBegin.Add(itemLength);
	}

	private static int ComupteSpanDays(DateTime dt1, DateTime dt2)
	{
		return Math.Abs((dt1.Date - dt2.Date).Days);
	}

	private static int ComputeSpanMonths(DateTime dt1, DateTime dt2)
	{
		if (dt1 > dt2)
		{
			DateTime dateTime = dt1;
			dt1 = dt2;
			dt2 = dateTime;
		}
		int num = 12;
		int num2 = dt2.Year - dt1.Year;
		int num3 = dt2.Month - dt1.Month;
		return num3 + num2 * num;
	}

	private static DateTime ComputeTargetDateOfMonth(DateTime dt, RecurrenceRule rule)
	{
		DateTime dateTime = new DateTime(dt.Year, dt.Month, 1);
		DateTime lastDayOfMonth = dateTime.AddMonths(1).AddDays(-1.0);
		if (rule.Ordinal == RecurrenceRule.OrdinalType.None)
		{
			int num = rule.Day;
			int day = lastDayOfMonth.Day;
			if (day < num)
			{
				num = day;
			}
			return dateTime.AddDays(num - 1);
		}
		int position = -1;
		switch (rule.Ordinal)
		{
		case RecurrenceRule.OrdinalType.First:
			position = 0;
			break;
		case RecurrenceRule.OrdinalType.Second:
			position = 1;
			break;
		case RecurrenceRule.OrdinalType.Third:
			position = 2;
			break;
		case RecurrenceRule.OrdinalType.Fourth:
			position = 3;
			break;
		}
		DateTime result = dateTime;
		if (rule.IsDay)
		{
			result = ComputeTargetDateOfMonthDay(dateTime, lastDayOfMonth, position);
		}
		else if (rule.IsWeekday || rule.IsWeekendDay)
		{
			result = ComputeTargetDateOfMonthWeekday(dateTime, lastDayOfMonth, position, rule);
		}
		else if (rule.DaysOfWeek != null && rule.DaysOfWeek.Count > 0)
		{
			result = ComputeTargetDateOfMonthDayOfWeek(dateTime, position, rule);
		}
		return result;
	}

	private static DateTime ComputeTargetDateOfMonthDay(DateTime firstDayOfMonth, DateTime lastDayOfMonth, int position)
	{
		if (position < 0)
		{
			return lastDayOfMonth;
		}
		return firstDayOfMonth.AddDays(position);
	}

	private static DateTime ComputeTargetDateOfMonthWeekday(DateTime firstDayOfMonth, DateTime lastDayOfMonth, int position, RecurrenceRule rule)
	{
		DateTime result;
		if (position < 0)
		{
			result = lastDayOfMonth;
			while ((!rule.IsWeekday || result.DayOfWeek == DayOfWeek.Saturday || result.DayOfWeek == DayOfWeek.Sunday) && (!rule.IsWeekendDay || (result.DayOfWeek != DayOfWeek.Saturday && result.DayOfWeek != DayOfWeek.Sunday)))
			{
				result = result.AddDays(-1.0);
			}
		}
		else
		{
			result = firstDayOfMonth;
			while (true)
			{
				if ((rule.IsWeekday && (result.DayOfWeek == DayOfWeek.Saturday || result.DayOfWeek == DayOfWeek.Sunday)) || (rule.IsWeekendDay && result.DayOfWeek != DayOfWeek.Saturday && result.DayOfWeek != DayOfWeek.Sunday))
				{
					result = result.AddDays(1.0);
					continue;
				}
				if (position <= 0)
				{
					break;
				}
				result = result.AddDays(1.0);
				position--;
			}
		}
		return result;
	}

	private static DateTime ComputeTargetDateOfMonthDayOfWeek(DateTime firstDayOfMonth, int position, RecurrenceRule rule)
	{
		int num = Enum.GetNames(typeof(DayOfWeek)).Length;
		DayOfWeek dayOfWeek = rule.DaysOfWeek[0];
		DateTime dateTime;
		if (position < 0)
		{
			dateTime = firstDayOfMonth.AddMonths(1);
			int num2 = Math.Abs(dateTime.DayOfWeek - dayOfWeek);
			num2 = ((dateTime.DayOfWeek > dayOfWeek) ? (-num2) : (num2 - num));
			return dateTime.AddDays(num2);
		}
		dateTime = firstDayOfMonth;
		int num3 = 0;
		if (dayOfWeek < dateTime.DayOfWeek)
		{
			num3 = dayOfWeek - dateTime.DayOfWeek + num;
		}
		else if (dayOfWeek > dateTime.DayOfWeek)
		{
			num3 = dayOfWeek - dateTime.DayOfWeek;
		}
		num3 += num * position;
		return dateTime.AddDays(num3);
	}

	private static DateTime GetValidDate(int year, int month, int day)
	{
		int day2 = day;
		int day3 = new DateTime(year, month, 1).AddMonths(1).AddDays(-1.0).Day;
		if (day3 < day)
		{
			day2 = day3;
		}
		return new DateTime(year, month, day2);
	}

	private static string GenerateRecurrenceItemId(int masterId, DateTime time, SPTimeZone timeZone, bool isAllDay)
	{
		DateTime dtValue = ((!isAllDay) ? timeZone.LocalTimeToUTC(time) : time);
		string format = "{0}.0.{1}";
		return string.Format(CultureInfo.InvariantCulture, format, new object[2]
		{
			masterId,
			SPUtility.CreateISO8601DateTimeFromSystemDateTime(dtValue)
		});
	}

	private static string GenerateExceptionItemId(int itemId, int masterId, int type)
	{
		string text = "{0}.1.{1}";
		string text2 = "{0}.2.{1}";
		string format = text;
		if (type == 3)
		{
			format = text2;
		}
		return string.Format(CultureInfo.InvariantCulture, format, new object[2] { itemId, masterId });
	}

	private static SPItem FindItemById(IList<SPItem> items, string id)
	{
		SPItem result = null;
		foreach (SPItem item in items)
		{
			if (Convert.ToString(item["ID"], CultureInfo.InvariantCulture) == id)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	private static SPItem FindItemByBeginEnd(IList<SPItem> items, string beginFieldName, string endFieldName, DateTime start, DateTime end)
	{
		foreach (SPItem item in items)
		{
			DateTime dateTime = (DateTime)item[beginFieldName];
			DateTime dateTime2 = (DateTime)item[endFieldName];
			if (dateTime == start && dateTime2 == end)
			{
				return item;
			}
		}
		return null;
	}

	private static SPTimeZone GetTimeZone(SPItem item, SPTimeZone localTZ)
	{
		if (item["TimeZone"] == null)
		{
			return localTZ;
		}
		ushort wID = Convert.ToUInt16(item["TimeZone"], CultureInfo.InvariantCulture);
		return new SPTimeZone(wID);
	}

	internal static int GetMasterId(SPItem item)
	{
		int result = 0;
		int eventType = GetEventType(item);
		string stringFieldValue = SafeFieldAccessor.GetStringFieldValue(item, "ID");
		if (eventType == 1 && !stringFieldValue.Contains('.'))
		{
			result = SafeFieldAccessor.GetIntegerFieldValue(item, "ID");
		}
		else if (eventType == 4 || eventType == 3)
		{
			result = SafeFieldAccessor.GetIntegerFieldValue(item, "MasterSeriesItemID");
		}
		return result;
	}

	internal static int GetEventType(SPItem item)
	{
		return SafeFieldAccessor.GetIntegerFieldValue(item, "EventType");
	}
}
