using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D93 RID: 3475
	internal class CalendarItemRetriever
	{
		// Token: 0x060095E2 RID: 38370 RVA: 0x00403D53 File Offset: 0x00401F53
		internal void SetFilterUsers(IList<int> ids)
		{
			this.m_filterFieldName = "ParticipantsPicker";
			this.m_filterIds = ids;
		}

		// Token: 0x060095E3 RID: 38371 RVA: 0x00403D67 File Offset: 0x00401F67
		internal void SetFilterResources(IList<int> ids)
		{
			this.m_filterFieldName = "Facilities";
			this.m_filterIds = ids;
		}

		// Token: 0x060095E4 RID: 38372 RVA: 0x00403D7C File Offset: 0x00401F7C
		internal IEnumerable<SPItem> RetrieveItems(SPList list, SPView view, string viewType, string selectedDate, SPTimeZone targetTimeZone, SPTimeZone viewTimeZone)
		{
			CalendarRange calendarRange = CalendarRange.CreateRange(viewType, selectedDate);
			SimpleDate simpleDate = default(SimpleDate);
			SimpleDate simpleDate2 = default(SimpleDate);
			SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, calendarRange.StartJulianDay, ref simpleDate);
			SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, calendarRange.EndJulianDay, ref simpleDate2);
			if (viewTimeZone.ID != targetTimeZone.ID)
			{
				DateTime dateTime = viewTimeZone.LocalTimeToUTC(new DateTime(simpleDate.Year, simpleDate.Month, simpleDate.Day));
				this.m_rangeBegin = targetTimeZone.UTCToLocalTime(dateTime).Date;
				DateTime dateTime2 = viewTimeZone.LocalTimeToUTC(new DateTime(simpleDate2.Year, simpleDate2.Month, simpleDate2.Day));
				this.m_rangeEnd = targetTimeZone.UTCToLocalTime(dateTime2).Date.AddDays(2.0);
			}
			else
			{
				this.m_rangeBegin = new DateTime(simpleDate.Year, simpleDate.Month, simpleDate.Day);
				this.m_rangeEnd = new DateTime(simpleDate2.Year, simpleDate2.Month, simpleDate2.Day).AddDays(1.0);
			}
			this.ResolveTitleLocationFieldNames(view.ViewData, viewType);
			this.m_recurrenceEnabled = view.RecurrenceRowset;
			if (string.IsNullOrEmpty(this.m_fldLocation) && viewType == "month" && list.BaseTemplate == SPListTemplateType.Events)
			{
				this.m_fldLocation = "Location";
			}
			return this.RetrieveInternal(list, new SPQuery(view)
			{
				RowLimit = 0U
			}, targetTimeZone);
		}

		// Token: 0x060095E5 RID: 38373 RVA: 0x00403F0E File Offset: 0x0040210E
		internal IEnumerable<SPItem> RetrieveItems(SPList list, SPQuery query, DateTime begin, DateTime end, SPTimeZone timeZone)
		{
			this.m_rangeBegin = begin;
			this.m_rangeEnd = end;
			this.m_fldTitle = "Title";
			this.m_fldLocation = "Location";
			this.m_recurrenceEnabled = true;
			return this.RetrieveInternal(list, query, timeZone);
		}

		// Token: 0x060095E6 RID: 38374 RVA: 0x00403F48 File Offset: 0x00402148
		internal IEnumerable<SPCalendarItem> ConvertItemType(IEnumerable<SPItem> items)
		{
			List<SPCalendarItem> list = new List<SPCalendarItem>();
			foreach (SPItem spitem in items)
			{
				int num = (this.m_recurrenceEnabled ? SafeFieldAccessor.GetIntegerFieldValue(spitem, "EventType") : 0);
				DateTime dateTime = SafeFieldAccessor.GetDateTimeFieldValue(spitem, this.m_fldBegin);
				DateTime dateTime2 = SafeFieldAccessor.GetDateTimeFieldValue(spitem, this.m_fldEnd);
				if (!(dateTime == DateTime.MinValue) || !(dateTime2 == DateTime.MinValue))
				{
					if (dateTime == DateTime.MinValue)
					{
						dateTime = dateTime2;
					}
					else if (dateTime2 == DateTime.MinValue)
					{
						dateTime2 = dateTime;
					}
					list.Add(new SPCalendarItem(0, dateTime, dateTime2, true, SafeFieldAccessor.GetBoolFieldValue(spitem, "fAllDayEvent"), SafeFieldAccessor.GetFieldValueAsText(spitem, this.m_fldTitle), SafeFieldAccessor.GetStringFieldValue(spitem, "ID"), string.Empty, SafeFieldAccessor.GetFieldValueAsText(spitem, this.m_fldLocation), num == 1, num == 4, null, null, null)
					{
						Permissions = SafeFieldAccessor.GetStringFieldValue(spitem, "PermMask")
					});
				}
			}
			return list;
		}

		// Token: 0x060095E7 RID: 38375 RVA: 0x00404074 File Offset: 0x00402274
		private void ResolveTitleLocationFieldNames(string viewData, string viewType)
		{
			string text = "<ViewData>" + viewData + "</ViewData>";
			CalendarViewDataHandler calendarViewDataHandler = new CalendarViewDataHandler(text, viewType);
			this.m_fldTitle = calendarViewDataHandler.TitleFieldName;
			this.m_fldLocation = calendarViewDataHandler.SubHeadingFieldName;
		}

		// Token: 0x060095E8 RID: 38376 RVA: 0x0040414C File Offset: 0x0040234C
		private IEnumerable<SPItem> RetrieveInternal(SPList list, SPQuery query, SPTimeZone timeZone)
		{
			SPQuery spquery = new SPQuery(query);
			string[] array = CalendarSourceView.RetrieveDateFieldNames(query.Query);
			this.m_fldBegin = array[0] ?? "EventDate";
			this.m_fldEnd = array[1] ?? "EndDate";
			spquery.Query = WhereQueryModifier.ReplaceDateRangeOverlap(query.Query, this.m_rangeBegin, this.m_rangeEnd, this.m_fldBegin, this.m_fldEnd);
			if (list.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
			{
				spquery.Query = WhereQueryModifier.ModifyQueryForSingleColumnPossibilities(spquery.Query, this.m_rangeBegin, this.m_rangeEnd, this.m_fldBegin, this.m_fldEnd);
			}
			if (this.m_filterFieldName != null && this.m_filterIds != null)
			{
				spquery.Query = WhereQueryModifier.AppendEntityFilter(spquery.Query, this.m_filterFieldName, this.m_filterIds);
			}
			this.UpdateViewFields(spquery, list);
			IEnumerable<SPItem> enumerable = this.RetrieveItemsWithRecurrence(list, spquery, query.Query, timeZone);
			IEnumerable<SPItem> enumerable2 = enumerable.Where<SPItem>((SPItem item) => (SafeFieldAccessor.GetDateTimeFieldValue(item, this.m_fldBegin) < this.m_rangeBegin && SafeFieldAccessor.GetDateTimeFieldValue(item, this.m_fldEnd) <= this.m_rangeBegin) || (SafeFieldAccessor.GetDateTimeFieldValue(item, this.m_fldBegin) >= this.m_rangeEnd && SafeFieldAccessor.GetDateTimeFieldValue(item, this.m_fldEnd) >= this.m_rangeEnd));
			enumerable = from item in enumerable.Except<SPItem>(enumerable2, new CalendarItemRetriever.SPRecurrenceItemComparer())
				orderby item[this.m_fldBegin], Convert.ToString(item["ID"], CultureInfo.InvariantCulture)
				select item;
			if (0U < query.RowLimit && query.RowLimit <= 2147483647U && (long)enumerable.Count<SPItem>() > (long)((ulong)query.RowLimit))
			{
				int num = Convert.ToInt32(query.RowLimit, CultureInfo.InvariantCulture);
				enumerable = enumerable.Take<SPItem>(num);
			}
			return enumerable;
		}

		// Token: 0x060095E9 RID: 38377 RVA: 0x004042D0 File Offset: 0x004024D0
		private void UpdateViewFields(SPQuery targetQuery, SPList list)
		{
			string[] array = new string[] { this.m_fldBegin, this.m_fldEnd, this.m_fldTitle, this.m_fldLocation };
			string[] array2 = new string[] { "EventType", "fRecurrence", "RecurrenceData", "RecurrenceID", "MasterSeriesItemID", "TimeZone", "XMLTZone" };
			HashSet<string> hashSet = new HashSet<string>(array);
			if (this.m_recurrenceEnabled)
			{
				SPField fieldByInternalName = list.Fields.GetFieldByInternalName("fRecurrence", false);
				if (fieldByInternalName != null && fieldByInternalName.Type == SPFieldType.Recurrence)
				{
					foreach (string text in array2)
					{
						if (list.Fields.GetFieldByInternalName(text, false) == null)
						{
							this.m_recurrenceEnabled = false;
							break;
						}
						if (!hashSet.Contains(text))
						{
							hashSet.Add(text);
						}
					}
				}
				else
				{
					this.m_recurrenceEnabled = false;
				}
			}
			StringBuilder stringBuilder = new StringBuilder(targetQuery.ViewFields);
			foreach (string text2 in hashSet)
			{
				stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", text2);
			}
			targetQuery.ViewFields = stringBuilder.ToString();
		}

		// Token: 0x060095EA RID: 38378 RVA: 0x0040444C File Offset: 0x0040264C
		private IEnumerable<SPItem> RetrieveItemsWithRecurrence(SPList list, SPQuery targetQuery, string orginalQuery, SPTimeZone timeZone)
		{
			IEnumerable<SPItem> enumerable = BigListItemRetriever.Retrieve(list, targetQuery);
			if (enumerable.Count<SPItem>() == 0 || !this.m_recurrenceEnabled)
			{
				return enumerable;
			}
			List<SPItem> list2 = null;
			if (enumerable.Count<SPItem>() > 500)
			{
				list2 = new List<SPItem>();
				foreach (SPItem spitem in enumerable)
				{
					list2.Add(spitem);
				}
			}
			List<int> list3 = new List<int>();
			int i = 0;
			int num = enumerable.Count<SPItem>();
			while (i < num)
			{
				int num2 = num - i;
				if (num2 > 500)
				{
					num2 = 500;
				}
				string exceptionQuery = this.GetExceptionQuery((list2 != null) ? list2.GetRange(i, num2) : enumerable);
				if (exceptionQuery != null)
				{
					targetQuery.ViewXml = null;
					targetQuery.Query = exceptionQuery;
					IEnumerable<SPItem> enumerable2 = BigListItemRetriever.Retrieve(list, targetQuery);
					if (enumerable2.Count<SPItem>() > 0)
					{
						CalendarItemRetriever.SPItemComparer spitemComparer = new CalendarItemRetriever.SPItemComparer();
						string exceptionWithFilterQuery = this.GetExceptionWithFilterQuery(exceptionQuery, orginalQuery);
						if (exceptionWithFilterQuery != exceptionQuery)
						{
							targetQuery.ViewXml = null;
							targetQuery.Query = exceptionWithFilterQuery;
							IEnumerable<SPItem> enumerable3 = BigListItemRetriever.Retrieve(list, targetQuery);
							IEnumerable<int> enumerable4 = from item in enumerable2.Except<SPItem>(enumerable3, spitemComparer)
								select item.ID;
							list3.AddRange(enumerable4);
						}
						enumerable = enumerable.Union<SPItem>(enumerable2, spitemComparer);
					}
				}
				i += 500;
			}
			return RecurrenceItemExpander.Expand(enumerable, list3, this.m_rangeBegin, this.m_rangeEnd, this.m_fldBegin, this.m_fldEnd, timeZone);
		}

		// Token: 0x060095EB RID: 38379 RVA: 0x004045E4 File Offset: 0x004027E4
		private string GetExceptionWithFilterQuery(string exceptionQuery, string orginalQuery)
		{
			string filterFromOriginalQuery = WhereQueryModifier.GetFilterFromOriginalQuery(orginalQuery);
			if (filterFromOriginalQuery != null)
			{
				exceptionQuery = WhereQueryModifier.AppendCondition(exceptionQuery, filterFromOriginalQuery);
			}
			if (this.m_filterFieldName != null && this.m_filterIds != null)
			{
				exceptionQuery = WhereQueryModifier.AppendEntityFilter(exceptionQuery, this.m_filterFieldName, this.m_filterIds);
			}
			return exceptionQuery;
		}

		// Token: 0x060095EC RID: 38380 RVA: 0x0040462C File Offset: 0x0040282C
		private string GetExceptionQuery(IEnumerable<SPItem> rangedItems)
		{
			List<int> list = new List<int>();
			foreach (SPItem spitem in rangedItems)
			{
				int num = Convert.ToInt32(spitem["EventType"], CultureInfo.InvariantCulture);
				if (num == 1)
				{
					list.Add(Convert.ToInt32(spitem["ID"], CultureInfo.InvariantCulture));
				}
			}
			if (list.Count<int>() == 0)
			{
				return null;
			}
			return WhereQueryModifier.GenerateExceptionQuery(list);
		}

		// Token: 0x04005372 RID: 21362
		private DateTime m_rangeBegin;

		// Token: 0x04005373 RID: 21363
		private DateTime m_rangeEnd;

		// Token: 0x04005374 RID: 21364
		private string m_fldTitle;

		// Token: 0x04005375 RID: 21365
		private string m_fldLocation;

		// Token: 0x04005376 RID: 21366
		private string m_fldBegin;

		// Token: 0x04005377 RID: 21367
		private string m_fldEnd;

		// Token: 0x04005378 RID: 21368
		private IList<int> m_filterIds;

		// Token: 0x04005379 RID: 21369
		private string m_filterFieldName;

		// Token: 0x0400537A RID: 21370
		private bool m_recurrenceEnabled;

		// Token: 0x02000D94 RID: 3476
		private class SPItemComparer : IEqualityComparer<SPItem>
		{
			// Token: 0x060095F2 RID: 38386 RVA: 0x004046C0 File Offset: 0x004028C0
			public bool Equals(SPItem x, SPItem y)
			{
				return x.ID == y.ID;
			}

			// Token: 0x060095F3 RID: 38387 RVA: 0x004046D0 File Offset: 0x004028D0
			public int GetHashCode(SPItem obj)
			{
				return obj.ID.GetHashCode();
			}
		}

		// Token: 0x02000D95 RID: 3477
		private class SPRecurrenceItemComparer : IEqualityComparer<SPItem>
		{
			// Token: 0x060095F5 RID: 38389 RVA: 0x004046F3 File Offset: 0x004028F3
			public bool Equals(SPItem x, SPItem y)
			{
				return Convert.ToString(x["ID"], CultureInfo.InvariantCulture) == Convert.ToString(y["ID"], CultureInfo.InvariantCulture);
			}

			// Token: 0x060095F6 RID: 38390 RVA: 0x00404724 File Offset: 0x00402924
			public int GetHashCode(SPItem obj)
			{
				return Convert.ToString(obj["ID"], CultureInfo.InvariantCulture).GetHashCode();
			}
		}
	}
}
