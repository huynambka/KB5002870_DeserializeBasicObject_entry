using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D9E RID: 3486
	internal static class RecurrenceItemExpander
	{
		// Token: 0x0600961D RID: 38429 RVA: 0x00405A68 File Offset: 0x00403C68
		internal static IEnumerable<SPItem> Expand(IEnumerable<SPItem> items, IEnumerable<int> excludeExceptionIds, DateTime rangeBegin, DateTime rangeEnd, string beginFieldName, string endFieldName, SPTimeZone timeZone)
		{
			List<SPItem> list = new List<SPItem>();
			Dictionary<int, SPItem> dictionary = new Dictionary<int, SPItem>();
			Dictionary<int, IList<SPItem>> dictionary2 = new Dictionary<int, IList<SPItem>>();
			foreach (SPItem spitem in items)
			{
				if (SafeFieldAccessor.GetBoolFieldValue(spitem, "fRecurrence") && RecurrenceItemExpander.GetEventType(spitem) == 1)
				{
					int integerFieldValue = SafeFieldAccessor.GetIntegerFieldValue(spitem, "ID");
					if (!dictionary2.ContainsKey(integerFieldValue))
					{
						dictionary2.Add(integerFieldValue, new List<SPItem>());
						dictionary.Add(integerFieldValue, spitem);
					}
				}
			}
			foreach (SPItem spitem2 in items)
			{
				int masterId = RecurrenceItemExpander.GetMasterId(spitem2);
				if (masterId != spitem2.ID)
				{
					if (!dictionary.ContainsKey(masterId))
					{
						switch (RecurrenceItemExpander.GetEventType(spitem2))
						{
						case 3:
							break;
						case 4:
						{
							SPItem spitem3 = spitem2;
							SPListItem splistItem = spitem2 as SPListItem;
							if (splistItem != null)
							{
								spitem3 = new ExpandedCalendarItem(splistItem);
								spitem3["ID"] = splistItem.RecurrenceID;
							}
							list.Add(spitem3);
							break;
						}
						default:
							list.Add(spitem2);
							break;
						}
					}
					else
					{
						dictionary2[masterId].Add(spitem2);
					}
				}
			}
			foreach (int num in dictionary.Keys)
			{
				IList<SPItem> list2 = RecurrenceItemExpander.ExpandSeriesItem(dictionary[num], beginFieldName, endFieldName, rangeBegin, rangeEnd, timeZone);
				if (list2 != null)
				{
					RecurrenceItemExpander.ApplyRelatedItems(dictionary[num], list2, dictionary2[num], excludeExceptionIds, beginFieldName, endFieldName, timeZone);
					list.AddRange(list2);
				}
			}
			return list;
		}

		// Token: 0x0600961E RID: 38430 RVA: 0x00405C48 File Offset: 0x00403E48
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
				ULS.SendTraceTag(3253330U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Bad XML in calendar recurrence: {0}: {1}", new object[] { ex.Message, stringFieldValue });
				return null;
			}
			bool boolFieldValue = SafeFieldAccessor.GetBoolFieldValue(masterItem, "fAllDayEvent");
			SPTimeZone timeZone = RecurrenceItemExpander.GetTimeZone(masterItem, localTZ);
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
			TimeSpan timeSpan = RecurrenceItemExpander.CalculateItemLength(dateTime, dateTime2);
			DateTime dateTime3 = recurrenceTimeZoneConverter.ToOriginal(localTimeRangeBegin);
			DateTime dateTime4 = recurrenceTimeZoneConverter.ToOriginal(localTimeRangeEnd);
			if (boolFieldValue)
			{
				dateTime3 = localTimeRangeBegin;
				dateTime4 = localTimeRangeEnd;
			}
			if ((new DateTime(dateTimeFieldValue.Ticks) + timeSpan).Day != dateTimeFieldValue.Day)
			{
				dateTime3 = dateTime3.AddDays(-1.0);
			}
			dateTime3 = RecurrenceItemExpander.ComputeExpandBegin(dateTime3, dateTime, recurrenceRule);
			dateTime4 = RecurrenceItemExpander.ComputeExpandEnd(dateTime4, dateTime, dateTime2, recurrenceRule, timeZone);
			List<SPItem> list = new List<SPItem>();
			DateTime dateTime5 = dateTime3.Date;
			for (;;)
			{
				DateTime dateTime6 = RecurrenceItemExpander.ComputeTargetBegin(dateTime5, dateTime, recurrenceRule);
				DateTime dateTime7 = RecurrenceItemExpander.ComputeTargetEnd(dateTime6, timeSpan);
				bool flag = (dateTime7 - dateTime6).Ticks == 0L;
				if (dateTime4 < dateTime6 || (dateTime4 == dateTime6 && !flag) || 999 <= list.Count)
				{
					break;
				}
				if (recurrenceRule.Type == RecurrenceRule.RecurrenceType.Daily && recurrenceRule.IsWeekday && (dateTime6.DayOfWeek == DayOfWeek.Saturday || dateTime6.DayOfWeek == DayOfWeek.Sunday))
				{
					dateTime5 = RecurrenceItemExpander.IncrementDate(dateTime5, recurrenceRule);
				}
				else if (recurrenceRule.Type == RecurrenceRule.RecurrenceType.Weekly && !recurrenceRule.DaysOfWeek.Contains(dateTime6.DayOfWeek))
				{
					dateTime5 = RecurrenceItemExpander.IncrementDate(dateTime5, recurrenceRule);
				}
				else
				{
					if (dateTime3 < dateTime7 || (dateTime3 == dateTime7 && timeSpan.Ticks == 0L))
					{
						ExpandedCalendarItem expandedCalendarItem = new ExpandedCalendarItem(masterItem);
						if (boolFieldValue)
						{
							expandedCalendarItem[beginFieldName] = dateTime6;
							expandedCalendarItem[endFieldName] = dateTime7;
						}
						else
						{
							expandedCalendarItem[beginFieldName] = recurrenceTimeZoneConverter.ToLocal(dateTime6);
							expandedCalendarItem[endFieldName] = recurrenceTimeZoneConverter.ToLocal(dateTime7);
						}
						int integerFieldValue = SafeFieldAccessor.GetIntegerFieldValue(masterItem, "ID");
						string text = RecurrenceItemExpander.GenerateRecurrenceItemId(integerFieldValue, (DateTime)expandedCalendarItem[beginFieldName], localTZ, boolFieldValue);
						expandedCalendarItem["ID"] = text;
						if (999 > list.Count)
						{
							list.Add(expandedCalendarItem);
						}
					}
					dateTime5 = RecurrenceItemExpander.IncrementDate(dateTime5, recurrenceRule);
				}
			}
			return list;
		}

		// Token: 0x0600961F RID: 38431 RVA: 0x00405F38 File Offset: 0x00404138
		private static TimeSpan CalculateItemLength(DateTime itemBegin, DateTime itemEnd)
		{
			DateTime dateTime = new DateTime(itemBegin.Ticks);
			DateTime dateTime2 = dateTime.Date.AddHours((double)itemEnd.Hour).AddMinutes((double)itemEnd.Minute);
			int num = itemBegin.Hour * 60 + itemBegin.Minute;
			int num2 = itemEnd.Hour * 60 + itemEnd.Minute;
			if (num > num2)
			{
				dateTime2 = dateTime2.AddDays(1.0);
			}
			return dateTime2 - dateTime;
		}

		// Token: 0x06009620 RID: 38432 RVA: 0x00405FC0 File Offset: 0x004041C0
		private static DateTime IncrementDate(DateTime dt, RecurrenceRule rule)
		{
			DateTime dateTime = dt;
			if (rule.Type == RecurrenceRule.RecurrenceType.Daily)
			{
				dateTime = dt.AddDays((double)rule.Frequency);
			}
			else if (rule.Type == RecurrenceRule.RecurrenceType.Weekly)
			{
				int num = Enum.GetNames(typeof(DayOfWeek)).Count<string>();
				dateTime = dt.AddDays(1.0);
				if (dateTime.DayOfWeek == rule.FirstDayOfWeek && rule.Frequency > 1)
				{
					dateTime = dateTime.AddDays((double)(num * (rule.Frequency - 1)));
				}
			}
			else if (rule.Type == RecurrenceRule.RecurrenceType.Monthly || rule.Type == RecurrenceRule.RecurrenceType.MonthlyByDay)
			{
				dateTime = dt.AddMonths(rule.Frequency);
			}
			else if (rule.Type == RecurrenceRule.RecurrenceType.Yearly || rule.Type == RecurrenceRule.RecurrenceType.YearlyByDay)
			{
				dateTime = dt.AddYears(rule.Frequency);
			}
			return dateTime;
		}

		// Token: 0x06009621 RID: 38433 RVA: 0x0040608C File Offset: 0x0040428C
		private static void ApplyRelatedItems(SPItem masterItem, IList<SPItem> expanded, IEnumerable<SPItem> related, IEnumerable<int> excludeExceptionIds, string beginFieldName, string endFieldName, SPTimeZone localTimeZone)
		{
			foreach (SPItem spitem in related)
			{
				int integerFieldValue = SafeFieldAccessor.GetIntegerFieldValue(masterItem, "ID");
				DateTime dateTimeFieldValue = SafeFieldAccessor.GetDateTimeFieldValue(spitem, "RecurrenceID");
				string text = RecurrenceItemExpander.GenerateRecurrenceItemId(integerFieldValue, dateTimeFieldValue, localTimeZone, false);
				SPItem spitem2 = RecurrenceItemExpander.FindItemById(expanded, text);
				if (spitem2 != null)
				{
					expanded.Remove(spitem2);
				}
				int eventType = RecurrenceItemExpander.GetEventType(spitem);
				if (eventType == 4 && (excludeExceptionIds == null || !excludeExceptionIds.Contains(spitem.ID)))
				{
					DateTime dateTimeFieldValue2 = SafeFieldAccessor.GetDateTimeFieldValue(spitem, beginFieldName);
					DateTime dateTimeFieldValue3 = SafeFieldAccessor.GetDateTimeFieldValue(spitem, endFieldName);
					spitem2 = RecurrenceItemExpander.FindItemByBeginEnd(expanded, beginFieldName, endFieldName, dateTimeFieldValue2, dateTimeFieldValue3);
					if (spitem2 != null)
					{
						if (RecurrenceItemExpander.GetEventType(spitem2) == 4)
						{
							continue;
						}
						expanded.Remove(spitem2);
					}
					SPItem spitem3 = new ExpandedCalendarItem(spitem);
					string text2 = RecurrenceItemExpander.GenerateExceptionItemId(spitem.ID, integerFieldValue, eventType);
					spitem3["ID"] = text2;
					expanded.Add(spitem3);
				}
			}
		}

		// Token: 0x06009622 RID: 38434 RVA: 0x00406198 File Offset: 0x00404398
		private static DateTime ComputeExpandBegin(DateTime rangeBegin, DateTime orgTimeItemBegin, RecurrenceRule rule)
		{
			DateTime dateTime = new DateTime(orgTimeItemBegin.Ticks);
			if (rangeBegin <= dateTime)
			{
				return new DateTime(dateTime.Ticks);
			}
			DateTime dateTime2 = default(DateTime);
			switch (rule.Type)
			{
			case RecurrenceRule.RecurrenceType.Daily:
				dateTime2 = RecurrenceItemExpander.ComputeExpandBeginDaily(rangeBegin, dateTime, rule);
				break;
			case RecurrenceRule.RecurrenceType.Weekly:
				dateTime2 = RecurrenceItemExpander.ComputeExpandBeginWeekly(rangeBegin, dateTime, rule);
				break;
			case RecurrenceRule.RecurrenceType.Monthly:
			case RecurrenceRule.RecurrenceType.MonthlyByDay:
				dateTime2 = RecurrenceItemExpander.ComputeExtractBeginMonthly(rangeBegin, dateTime, rule);
				break;
			case RecurrenceRule.RecurrenceType.Yearly:
			case RecurrenceRule.RecurrenceType.YearlyByDay:
				dateTime2 = RecurrenceItemExpander.ComputeExtractBeginYearly(rangeBegin, dateTime, rule);
				break;
			}
			return dateTime2;
		}

		// Token: 0x06009623 RID: 38435 RVA: 0x00406228 File Offset: 0x00404428
		private static DateTime ComputeExpandBeginDaily(DateTime rangeBegin, DateTime itemBegin, RecurrenceRule rule)
		{
			int num = RecurrenceItemExpander.ComupteSpanDays(rangeBegin, itemBegin);
			DateTime dateTime;
			if (num % rule.Frequency == 0)
			{
				dateTime = new DateTime(rangeBegin.Ticks);
			}
			else
			{
				int num2 = rule.Frequency - num % rule.Frequency;
				dateTime = rangeBegin.AddDays((double)num2);
			}
			return dateTime;
		}

		// Token: 0x06009624 RID: 38436 RVA: 0x00406274 File Offset: 0x00404474
		private static DateTime ComputeExpandBeginWeekly(DateTime rangeBegin, DateTime itemBegin, RecurrenceRule rule)
		{
			int num = Enum.GetNames(typeof(DayOfWeek)).Length;
			while (!rule.DaysOfWeek.Contains(itemBegin.DayOfWeek))
			{
				itemBegin = itemBegin.AddDays(1.0);
				if (itemBegin.DayOfWeek == rule.FirstDayOfWeek && rule.Frequency > 1)
				{
					itemBegin = itemBegin.AddDays((double)(num * (rule.Frequency - 1)));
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
					dateTime = dateTime.AddDays((double)(num * (rule.Frequency - 1)));
				}
			}
			return dateTime;
		}

		// Token: 0x06009625 RID: 38437 RVA: 0x00406368 File Offset: 0x00404568
		private static DateTime ComputeExtractBeginMonthly(DateTime rangeBegin, DateTime itemBegin, RecurrenceRule rule)
		{
			int num = RecurrenceItemExpander.ComputeSpanMonths(itemBegin, rangeBegin);
			DateTime dateTime;
			if (num % rule.Frequency == 0)
			{
				dateTime = new DateTime(rangeBegin.Ticks);
			}
			else
			{
				int num2 = rule.Frequency - num % rule.Frequency;
				dateTime = rangeBegin.AddMonths(num2);
			}
			dateTime = RecurrenceItemExpander.ComputeTargetDateOfMonth(dateTime, rule);
			dateTime = dateTime.Date.AddHours((double)itemBegin.Hour).AddMinutes((double)itemBegin.Minute);
			if (dateTime < rangeBegin)
			{
				dateTime = dateTime.AddMonths(rule.Frequency);
				dateTime = RecurrenceItemExpander.ComputeTargetDateOfMonth(dateTime, rule);
			}
			return dateTime;
		}

		// Token: 0x06009626 RID: 38438 RVA: 0x00406404 File Offset: 0x00404604
		private static DateTime ComputeExtractBeginYearly(DateTime rangeBegin, DateTime itemBegin, RecurrenceRule rule)
		{
			int num = Math.Abs(itemBegin.Year - rangeBegin.Year);
			DateTime dateTime;
			if (num % rule.Frequency == 0)
			{
				dateTime = new DateTime(rangeBegin.Ticks);
			}
			else
			{
				dateTime = rangeBegin.AddYears(rule.Frequency - num % rule.Frequency);
			}
			if (rule.Type == RecurrenceRule.RecurrenceType.Yearly)
			{
				dateTime = RecurrenceItemExpander.GetValidDate(dateTime.Year, rule.Month, rule.Day);
				dateTime = dateTime.Date.AddHours((double)itemBegin.Hour).AddMinutes((double)itemBegin.Minute);
				if (dateTime < rangeBegin)
				{
					dateTime = dateTime.AddYears(rule.Frequency);
				}
			}
			else if (rule.Type == RecurrenceRule.RecurrenceType.YearlyByDay)
			{
				dateTime = RecurrenceItemExpander.GetValidDate(dateTime.Year, rule.Month, 1);
				dateTime = RecurrenceItemExpander.ComputeTargetDateOfMonth(dateTime, rule);
				dateTime = dateTime.Date.AddHours((double)itemBegin.Hour).AddMinutes((double)itemBegin.Minute);
				if (dateTime < rangeBegin)
				{
					dateTime = RecurrenceItemExpander.GetValidDate(dateTime.Year + 1, rule.Month, 1);
					dateTime = RecurrenceItemExpander.ComputeTargetDateOfMonth(dateTime, rule);
				}
			}
			return dateTime;
		}

		// Token: 0x06009627 RID: 38439 RVA: 0x00406534 File Offset: 0x00404734
		private static DateTime ComputeExpandEnd(DateTime rangeEnd, DateTime orgTimeItemBegin, DateTime orgTimeItemEnd, RecurrenceRule rule, SPTimeZone orgTZ)
		{
			DateTime dateTime = new DateTime(orgTimeItemBegin.Ticks);
			DateTime dateTime2 = new DateTime(orgTimeItemEnd.Ticks);
			if (rule.HasWindowEnd)
			{
				dateTime2 = orgTZ.UTCToLocalTime(rule.WindowEnd).Date.AddDays(1.0);
			}
			DateTime date;
			if (dateTime2 < rangeEnd)
			{
				date = new DateTime(dateTime2.Ticks);
			}
			else
			{
				date = new DateTime(rangeEnd.Ticks);
			}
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
					DateTime dateTime4 = RecurrenceItemExpander.ComputeTargetBegin(dateTime3, orgTimeItemBegin, rule);
					if (rule.Type == RecurrenceRule.RecurrenceType.Daily && rule.IsWeekday && (dateTime4.DayOfWeek == DayOfWeek.Saturday || dateTime4.DayOfWeek == DayOfWeek.Sunday))
					{
						dateTime3 = RecurrenceItemExpander.IncrementDate(dateTime3, rule);
					}
					else if (rule.Type == RecurrenceRule.RecurrenceType.Weekly && !rule.DaysOfWeek.Contains(dateTime4.DayOfWeek))
					{
						dateTime3 = RecurrenceItemExpander.IncrementDate(dateTime3, rule);
					}
					else
					{
						if (dateTime4 >= dateTime)
						{
							num2++;
							if (num2 == num)
							{
								date = dateTime4.AddDays(1.0).Date;
								break;
							}
						}
						dateTime3 = RecurrenceItemExpander.IncrementDate(dateTime3, rule);
					}
				}
			}
			return date;
		}

		// Token: 0x06009628 RID: 38440 RVA: 0x0040669C File Offset: 0x0040489C
		private static DateTime ComputeTargetBegin(DateTime date, DateTime orgTimeBegin, RecurrenceRule rule)
		{
			DateTime dateTime = default(DateTime);
			if (rule.Type == RecurrenceRule.RecurrenceType.Daily || rule.Type == RecurrenceRule.RecurrenceType.Weekly)
			{
				dateTime = date.AddHours((double)orgTimeBegin.Hour).AddMinutes((double)orgTimeBegin.Minute);
			}
			else if (rule.Type == RecurrenceRule.RecurrenceType.Monthly || rule.Type == RecurrenceRule.RecurrenceType.MonthlyByDay)
			{
				dateTime = RecurrenceItemExpander.ComputeTargetDateOfMonth(date, rule).AddHours((double)orgTimeBegin.Hour).AddMinutes((double)orgTimeBegin.Minute);
			}
			else if (rule.Type == RecurrenceRule.RecurrenceType.Yearly || rule.Type == RecurrenceRule.RecurrenceType.YearlyByDay)
			{
				dateTime = RecurrenceItemExpander.GetValidDate(date.Year, rule.Month, 1);
				dateTime = RecurrenceItemExpander.ComputeTargetDateOfMonth(dateTime, rule).AddHours((double)orgTimeBegin.Hour).AddMinutes((double)orgTimeBegin.Minute);
			}
			return dateTime;
		}

		// Token: 0x06009629 RID: 38441 RVA: 0x00406774 File Offset: 0x00404974
		private static DateTime ComputeTargetEnd(DateTime itemBegin, TimeSpan itemLength)
		{
			return itemBegin.Add(itemLength);
		}

		// Token: 0x0600962A RID: 38442 RVA: 0x0040678C File Offset: 0x0040498C
		private static int ComupteSpanDays(DateTime dt1, DateTime dt2)
		{
			return Math.Abs((dt1.Date - dt2.Date).Days);
		}

		// Token: 0x0600962B RID: 38443 RVA: 0x004067BC File Offset: 0x004049BC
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

		// Token: 0x0600962C RID: 38444 RVA: 0x00406804 File Offset: 0x00404A04
		private static DateTime ComputeTargetDateOfMonth(DateTime dt, RecurrenceRule rule)
		{
			DateTime dateTime = new DateTime(dt.Year, dt.Month, 1);
			DateTime dateTime2 = dateTime.AddMonths(1).AddDays(-1.0);
			if (rule.Ordinal == RecurrenceRule.OrdinalType.None)
			{
				int num = rule.Day;
				int day = dateTime2.Day;
				if (day < num)
				{
					num = day;
				}
				return dateTime.AddDays((double)(num - 1));
			}
			int num2 = -1;
			switch (rule.Ordinal)
			{
			case RecurrenceRule.OrdinalType.First:
				num2 = 0;
				break;
			case RecurrenceRule.OrdinalType.Second:
				num2 = 1;
				break;
			case RecurrenceRule.OrdinalType.Third:
				num2 = 2;
				break;
			case RecurrenceRule.OrdinalType.Fourth:
				num2 = 3;
				break;
			}
			DateTime dateTime3 = dateTime;
			if (rule.IsDay)
			{
				dateTime3 = RecurrenceItemExpander.ComputeTargetDateOfMonthDay(dateTime, dateTime2, num2);
			}
			else if (rule.IsWeekday || rule.IsWeekendDay)
			{
				dateTime3 = RecurrenceItemExpander.ComputeTargetDateOfMonthWeekday(dateTime, dateTime2, num2, rule);
			}
			else if (rule.DaysOfWeek != null && rule.DaysOfWeek.Count > 0)
			{
				dateTime3 = RecurrenceItemExpander.ComputeTargetDateOfMonthDayOfWeek(dateTime, num2, rule);
			}
			return dateTime3;
		}

		// Token: 0x0600962D RID: 38445 RVA: 0x00406904 File Offset: 0x00404B04
		private static DateTime ComputeTargetDateOfMonthDay(DateTime firstDayOfMonth, DateTime lastDayOfMonth, int position)
		{
			DateTime dateTime;
			if (position < 0)
			{
				dateTime = lastDayOfMonth;
			}
			else
			{
				dateTime = firstDayOfMonth.AddDays((double)position);
			}
			return dateTime;
		}

		// Token: 0x0600962E RID: 38446 RVA: 0x00406924 File Offset: 0x00404B24
		private static DateTime ComputeTargetDateOfMonthWeekday(DateTime firstDayOfMonth, DateTime lastDayOfMonth, int position, RecurrenceRule rule)
		{
			DateTime dateTime;
			if (position < 0)
			{
				dateTime = lastDayOfMonth;
				while ((!rule.IsWeekday || dateTime.DayOfWeek == DayOfWeek.Saturday || dateTime.DayOfWeek == DayOfWeek.Sunday) && (!rule.IsWeekendDay || (dateTime.DayOfWeek != DayOfWeek.Saturday && dateTime.DayOfWeek != DayOfWeek.Sunday)))
				{
					dateTime = dateTime.AddDays(-1.0);
				}
			}
			else
			{
				dateTime = firstDayOfMonth;
				for (;;)
				{
					if ((rule.IsWeekday && (dateTime.DayOfWeek == DayOfWeek.Saturday || dateTime.DayOfWeek == DayOfWeek.Sunday)) || (rule.IsWeekendDay && dateTime.DayOfWeek != DayOfWeek.Saturday && dateTime.DayOfWeek != DayOfWeek.Sunday))
					{
						dateTime = dateTime.AddDays(1.0);
					}
					else
					{
						if (position <= 0)
						{
							break;
						}
						dateTime = dateTime.AddDays(1.0);
						position--;
					}
				}
			}
			return dateTime;
		}

		// Token: 0x0600962F RID: 38447 RVA: 0x004069F0 File Offset: 0x00404BF0
		private static DateTime ComputeTargetDateOfMonthDayOfWeek(DateTime firstDayOfMonth, int position, RecurrenceRule rule)
		{
			int num = Enum.GetNames(typeof(DayOfWeek)).Length;
			DayOfWeek dayOfWeek = rule.DaysOfWeek[0];
			DateTime dateTime;
			if (position < 0)
			{
				dateTime = firstDayOfMonth.AddMonths(1);
				int num2 = Math.Abs(dateTime.DayOfWeek - dayOfWeek);
				if (dateTime.DayOfWeek <= dayOfWeek)
				{
					num2 -= num;
				}
				else
				{
					num2 = -num2;
				}
				dateTime = dateTime.AddDays((double)num2);
			}
			else
			{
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
				dateTime = dateTime.AddDays((double)num3);
			}
			return dateTime;
		}

		// Token: 0x06009630 RID: 38448 RVA: 0x00406AA0 File Offset: 0x00404CA0
		private static DateTime GetValidDate(int year, int month, int day)
		{
			int num = day;
			DateTime dateTime = new DateTime(year, month, 1);
			int day2 = dateTime.AddMonths(1).AddDays(-1.0).Day;
			if (day2 < day)
			{
				num = day2;
			}
			return new DateTime(year, month, num);
		}

		// Token: 0x06009631 RID: 38449 RVA: 0x00406AEC File Offset: 0x00404CEC
		private static string GenerateRecurrenceItemId(int masterId, DateTime time, SPTimeZone timeZone, bool isAllDay)
		{
			DateTime dateTime;
			if (isAllDay)
			{
				dateTime = time;
			}
			else
			{
				dateTime = timeZone.LocalTimeToUTC(time);
			}
			string text = "{0}.0.{1}";
			return string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				masterId,
				SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime)
			});
		}

		// Token: 0x06009632 RID: 38450 RVA: 0x00406B38 File Offset: 0x00404D38
		private static string GenerateExceptionItemId(int itemId, int masterId, int type)
		{
			string text = "{0}.1.{1}";
			string text2 = "{0}.2.{1}";
			string text3 = text;
			if (type == 3)
			{
				text3 = text2;
			}
			return string.Format(CultureInfo.InvariantCulture, text3, new object[] { itemId, masterId });
		}

		// Token: 0x06009633 RID: 38451 RVA: 0x00406B84 File Offset: 0x00404D84
		private static SPItem FindItemById(IList<SPItem> items, string id)
		{
			SPItem spitem = null;
			foreach (SPItem spitem2 in items)
			{
				if (Convert.ToString(spitem2["ID"], CultureInfo.InvariantCulture) == id)
				{
					spitem = spitem2;
					break;
				}
			}
			return spitem;
		}

		// Token: 0x06009634 RID: 38452 RVA: 0x00406BEC File Offset: 0x00404DEC
		private static SPItem FindItemByBeginEnd(IList<SPItem> items, string beginFieldName, string endFieldName, DateTime start, DateTime end)
		{
			foreach (SPItem spitem in items)
			{
				DateTime dateTime = (DateTime)spitem[beginFieldName];
				DateTime dateTime2 = (DateTime)spitem[endFieldName];
				if (dateTime == start && dateTime2 == end)
				{
					return spitem;
				}
			}
			return null;
		}

		// Token: 0x06009635 RID: 38453 RVA: 0x00406C68 File Offset: 0x00404E68
		private static SPTimeZone GetTimeZone(SPItem item, SPTimeZone localTZ)
		{
			if (item["TimeZone"] == null)
			{
				return localTZ;
			}
			ushort num = Convert.ToUInt16(item["TimeZone"], CultureInfo.InvariantCulture);
			return new SPTimeZone(num);
		}

		// Token: 0x06009636 RID: 38454 RVA: 0x00406CA0 File Offset: 0x00404EA0
		internal static int GetMasterId(SPItem item)
		{
			int num = 0;
			int eventType = RecurrenceItemExpander.GetEventType(item);
			string stringFieldValue = SafeFieldAccessor.GetStringFieldValue(item, "ID");
			if (eventType == 1 && !stringFieldValue.Contains('.'))
			{
				num = SafeFieldAccessor.GetIntegerFieldValue(item, "ID");
			}
			else if (eventType == 4 || eventType == 3)
			{
				num = SafeFieldAccessor.GetIntegerFieldValue(item, "MasterSeriesItemID");
			}
			return num;
		}

		// Token: 0x06009637 RID: 38455 RVA: 0x00406CF3 File Offset: 0x00404EF3
		internal static int GetEventType(SPItem item)
		{
			return SafeFieldAccessor.GetIntegerFieldValue(item, "EventType");
		}

		// Token: 0x04005392 RID: 21394
		private const int MaxExpand = 999;
	}
}
