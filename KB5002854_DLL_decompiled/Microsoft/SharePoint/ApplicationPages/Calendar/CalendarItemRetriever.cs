using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class CalendarItemRetriever
{
	private class SPItemComparer : IEqualityComparer<SPItem>
	{
		public bool Equals(SPItem x, SPItem y)
		{
			return x.ID == y.ID;
		}

		public int GetHashCode(SPItem obj)
		{
			return obj.ID.GetHashCode();
		}
	}

	private class SPRecurrenceItemComparer : IEqualityComparer<SPItem>
	{
		public bool Equals(SPItem x, SPItem y)
		{
			return Convert.ToString(x["ID"], CultureInfo.InvariantCulture) == Convert.ToString(y["ID"], CultureInfo.InvariantCulture);
		}

		public int GetHashCode(SPItem obj)
		{
			return Convert.ToString(obj["ID"], CultureInfo.InvariantCulture).GetHashCode();
		}
	}

	private DateTime m_rangeBegin;

	private DateTime m_rangeEnd;

	private string m_fldTitle;

	private string m_fldLocation;

	private string m_fldBegin;

	private string m_fldEnd;

	private IList<int> m_filterIds;

	private string m_filterFieldName;

	private bool m_recurrenceEnabled;

	internal void SetFilterUsers(IList<int> ids)
	{
		m_filterFieldName = "ParticipantsPicker";
		m_filterIds = ids;
	}

	internal void SetFilterResources(IList<int> ids)
	{
		m_filterFieldName = "Facilities";
		m_filterIds = ids;
	}

	internal IEnumerable<SPItem> RetrieveItems(SPList list, SPView view, string viewType, string selectedDate, SPTimeZone targetTimeZone, SPTimeZone viewTimeZone)
	{
		CalendarRange calendarRange = CalendarRange.CreateRange(viewType, selectedDate);
		SimpleDate di = default(SimpleDate);
		SimpleDate di2 = default(SimpleDate);
		SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, calendarRange.StartJulianDay, ref di);
		SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, calendarRange.EndJulianDay, ref di2);
		if (viewTimeZone.ID != targetTimeZone.ID)
		{
			DateTime date = viewTimeZone.LocalTimeToUTC(new DateTime(di.Year, di.Month, di.Day));
			m_rangeBegin = targetTimeZone.UTCToLocalTime(date).Date;
			DateTime date2 = viewTimeZone.LocalTimeToUTC(new DateTime(di2.Year, di2.Month, di2.Day));
			m_rangeEnd = targetTimeZone.UTCToLocalTime(date2).Date.AddDays(2.0);
		}
		else
		{
			m_rangeBegin = new DateTime(di.Year, di.Month, di.Day);
			m_rangeEnd = new DateTime(di2.Year, di2.Month, di2.Day).AddDays(1.0);
		}
		ResolveTitleLocationFieldNames(view.ViewData, viewType);
		m_recurrenceEnabled = view.RecurrenceRowset;
		if (string.IsNullOrEmpty(m_fldLocation) && viewType == "month" && list.BaseTemplate == SPListTemplateType.Events)
		{
			m_fldLocation = "Location";
		}
		SPQuery sPQuery = new SPQuery(view);
		sPQuery.RowLimit = 0u;
		return RetrieveInternal(list, sPQuery, targetTimeZone);
	}

	internal IEnumerable<SPItem> RetrieveItems(SPList list, SPQuery query, DateTime begin, DateTime end, SPTimeZone timeZone)
	{
		m_rangeBegin = begin;
		m_rangeEnd = end;
		m_fldTitle = "Title";
		m_fldLocation = "Location";
		m_recurrenceEnabled = true;
		return RetrieveInternal(list, query, timeZone);
	}

	internal IEnumerable<SPCalendarItem> ConvertItemType(IEnumerable<SPItem> items)
	{
		List<SPCalendarItem> list = new List<SPCalendarItem>();
		foreach (SPItem item in items)
		{
			int num = (m_recurrenceEnabled ? SafeFieldAccessor.GetIntegerFieldValue(item, "EventType") : 0);
			DateTime dateTime = SafeFieldAccessor.GetDateTimeFieldValue(item, m_fldBegin);
			DateTime dateTime2 = SafeFieldAccessor.GetDateTimeFieldValue(item, m_fldEnd);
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
				SPCalendarItem sPCalendarItem = new SPCalendarItem(0, dateTime, dateTime2, hasEndDate: true, SafeFieldAccessor.GetBoolFieldValue(item, "fAllDayEvent"), SafeFieldAccessor.GetFieldValueAsText(item, m_fldTitle), SafeFieldAccessor.GetStringFieldValue(item, "ID"), string.Empty, SafeFieldAccessor.GetFieldValueAsText(item, m_fldLocation), num == 1, num == 4, null, null, null);
				sPCalendarItem.Permissions = SafeFieldAccessor.GetStringFieldValue(item, "PermMask");
				list.Add(sPCalendarItem);
			}
		}
		return list;
	}

	private void ResolveTitleLocationFieldNames(string viewData, string viewType)
	{
		string viewData2 = "<ViewData>" + viewData + "</ViewData>";
		CalendarViewDataHandler calendarViewDataHandler = new CalendarViewDataHandler(viewData2, viewType);
		m_fldTitle = calendarViewDataHandler.TitleFieldName;
		m_fldLocation = calendarViewDataHandler.SubHeadingFieldName;
	}

	private IEnumerable<SPItem> RetrieveInternal(SPList list, SPQuery query, SPTimeZone timeZone)
	{
		SPQuery sPQuery = new SPQuery(query);
		string[] array = CalendarSourceView.RetrieveDateFieldNames(query.Query);
		m_fldBegin = array[0] ?? "EventDate";
		m_fldEnd = array[1] ?? "EndDate";
		sPQuery.Query = WhereQueryModifier.ReplaceDateRangeOverlap(query.Query, m_rangeBegin, m_rangeEnd, m_fldBegin, m_fldEnd);
		if (list.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
		{
			sPQuery.Query = WhereQueryModifier.ModifyQueryForSingleColumnPossibilities(sPQuery.Query, m_rangeBegin, m_rangeEnd, m_fldBegin, m_fldEnd);
		}
		if (m_filterFieldName != null && m_filterIds != null)
		{
			sPQuery.Query = WhereQueryModifier.AppendEntityFilter(sPQuery.Query, m_filterFieldName, m_filterIds);
		}
		UpdateViewFields(sPQuery, list);
		IEnumerable<SPItem> enumerable = RetrieveItemsWithRecurrence(list, sPQuery, query.Query, timeZone);
		IEnumerable<SPItem> second = enumerable.Where((SPItem item) => (SafeFieldAccessor.GetDateTimeFieldValue(item, m_fldBegin) < m_rangeBegin && SafeFieldAccessor.GetDateTimeFieldValue(item, m_fldEnd) <= m_rangeBegin) || (SafeFieldAccessor.GetDateTimeFieldValue(item, m_fldBegin) >= m_rangeEnd && SafeFieldAccessor.GetDateTimeFieldValue(item, m_fldEnd) >= m_rangeEnd));
		enumerable = from item in enumerable.Except(second, new SPRecurrenceItemComparer())
			orderby item[m_fldBegin], Convert.ToString(item["ID"], CultureInfo.InvariantCulture)
			select item;
		if (0 < query.RowLimit && query.RowLimit <= int.MaxValue && enumerable.Count() > query.RowLimit)
		{
			int count = Convert.ToInt32(query.RowLimit, CultureInfo.InvariantCulture);
			enumerable = enumerable.Take(count);
		}
		return enumerable;
	}

	private void UpdateViewFields(SPQuery targetQuery, SPList list)
	{
		string[] collection = new string[4] { m_fldBegin, m_fldEnd, m_fldTitle, m_fldLocation };
		string[] array = new string[7] { "EventType", "fRecurrence", "RecurrenceData", "RecurrenceID", "MasterSeriesItemID", "TimeZone", "XMLTZone" };
		HashSet<string> hashSet = new HashSet<string>(collection);
		if (m_recurrenceEnabled)
		{
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName("fRecurrence", bThrowException: false);
			if (fieldByInternalName != null && fieldByInternalName.Type == SPFieldType.Recurrence)
			{
				string[] array2 = array;
				foreach (string text in array2)
				{
					fieldByInternalName = list.Fields.GetFieldByInternalName(text, bThrowException: false);
					if (fieldByInternalName == null)
					{
						m_recurrenceEnabled = false;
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
				m_recurrenceEnabled = false;
			}
		}
		StringBuilder stringBuilder = new StringBuilder(targetQuery.ViewFields);
		foreach (string item in hashSet)
		{
			stringBuilder.AppendFormat("<FieldRef Name=\"{0}\" />", item);
		}
		targetQuery.ViewFields = stringBuilder.ToString();
	}

	private IEnumerable<SPItem> RetrieveItemsWithRecurrence(SPList list, SPQuery targetQuery, string orginalQuery, SPTimeZone timeZone)
	{
		IEnumerable<SPItem> enumerable = BigListItemRetriever.Retrieve(list, targetQuery);
		if (enumerable.Count() == 0 || !m_recurrenceEnabled)
		{
			return enumerable;
		}
		List<SPItem> list2 = null;
		if (enumerable.Count() > 500)
		{
			list2 = new List<SPItem>();
			foreach (SPItem item in enumerable)
			{
				list2.Add(item);
			}
		}
		List<int> list3 = new List<int>();
		IEnumerable<int> enumerable2 = null;
		int i = 0;
		for (int num = enumerable.Count(); i < num; i += 500)
		{
			int num2 = num - i;
			if (num2 > 500)
			{
				num2 = 500;
			}
			string exceptionQuery = GetExceptionQuery((list2 != null) ? list2.GetRange(i, num2) : enumerable);
			if (exceptionQuery == null)
			{
				continue;
			}
			targetQuery.ViewXml = null;
			targetQuery.Query = exceptionQuery;
			IEnumerable<SPItem> enumerable3 = BigListItemRetriever.Retrieve(list, targetQuery);
			if (enumerable3.Count() <= 0)
			{
				continue;
			}
			SPItemComparer comparer = new SPItemComparer();
			string exceptionWithFilterQuery = GetExceptionWithFilterQuery(exceptionQuery, orginalQuery);
			if (exceptionWithFilterQuery != exceptionQuery)
			{
				targetQuery.ViewXml = null;
				targetQuery.Query = exceptionWithFilterQuery;
				IEnumerable<SPItem> second = BigListItemRetriever.Retrieve(list, targetQuery);
				enumerable2 = from item in enumerable3.Except(second, comparer)
					select item.ID;
				list3.AddRange(enumerable2);
			}
			enumerable = enumerable.Union(enumerable3, comparer);
		}
		return RecurrenceItemExpander.Expand(enumerable, list3, m_rangeBegin, m_rangeEnd, m_fldBegin, m_fldEnd, timeZone);
	}

	private string GetExceptionWithFilterQuery(string exceptionQuery, string orginalQuery)
	{
		string filterFromOriginalQuery = WhereQueryModifier.GetFilterFromOriginalQuery(orginalQuery);
		if (filterFromOriginalQuery != null)
		{
			exceptionQuery = WhereQueryModifier.AppendCondition(exceptionQuery, filterFromOriginalQuery);
		}
		if (m_filterFieldName != null && m_filterIds != null)
		{
			exceptionQuery = WhereQueryModifier.AppendEntityFilter(exceptionQuery, m_filterFieldName, m_filterIds);
		}
		return exceptionQuery;
	}

	private string GetExceptionQuery(IEnumerable<SPItem> rangedItems)
	{
		List<int> list = new List<int>();
		foreach (SPItem rangedItem in rangedItems)
		{
			int num = Convert.ToInt32(rangedItem["EventType"], CultureInfo.InvariantCulture);
			if (num == 1)
			{
				list.Add(Convert.ToInt32(rangedItem["ID"], CultureInfo.InvariantCulture));
			}
		}
		if (list.Count() == 0)
		{
			return null;
		}
		return WhereQueryModifier.GenerateExceptionQuery(list);
	}
}
