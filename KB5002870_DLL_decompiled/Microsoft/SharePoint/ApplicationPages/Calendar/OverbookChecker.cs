using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class OverbookChecker
{
	private const int RANGE_CHECK_MONTH = 6;

	private static SPRegionalSettings Settings => SPContext.Current.RegionalSettings;

	internal static bool IsOverbook(SPList list, SPItem target, bool isTargetRecurrence)
	{
		return IsOverbook(list, null, target, isTargetRecurrence, edit: false);
	}

	internal static bool IsOverbook(SPList list, string currentId, SPItem target, bool isTargetRecurrence)
	{
		return IsOverbook(list, currentId, target, isTargetRecurrence, edit: true);
	}

	private static bool IsOverbook(SPList list, string currentId, SPItem target, bool isTargetRecurrence, bool edit)
	{
		bool flag = false;
		if (edit && (SPUtility.IsInstanceID(currentId) || SPUtility.IsExceptionID(currentId)))
		{
			flag = true;
		}
		DateTime dateTime = ((DateTime)target["EventDate"]).AddDays(-1.0);
		DateTime dateTime2 = dateTime.AddMonths(6);
		IEnumerable<SPItem> enumerable = QueryPossibleConflictItems(list, dateTime, dateTime2, target["Facilities"]);
		if (enumerable.Count() == 0)
		{
			return false;
		}
		if (edit && !flag)
		{
			int id = Convert.ToInt32(currentId, CultureInfo.InvariantCulture);
			enumerable = enumerable.Where((SPItem listitem) => Convert.ToInt32(listitem["MasterSeriesItemID"]) != id && listitem.ID != id);
		}
		if (flag)
		{
			enumerable = enumerable.Where((SPItem listitem) => Convert.ToString(listitem["ID"]) != currentId);
		}
		IEnumerable<SPItem> enumerable2 = new SPItem[1] { target };
		if (isTargetRecurrence)
		{
			enumerable2 = RecurrenceItemExpander.Expand(enumerable2, null, dateTime, dateTime2, "EventDate", "EndDate", Settings.TimeZone);
		}
		foreach (SPItem item in enumerable2)
		{
			foreach (SPItem item2 in enumerable)
			{
				if (IsOverlapped(item, item2))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool IsOverlapped(SPItem target1, SPItem target2)
	{
		DateTime dateTime = (DateTime)target1["EventDate"];
		DateTime dateTime2 = (DateTime)target1["EndDate"];
		DateTime dateTime3 = (DateTime)target2["EventDate"];
		DateTime dateTime4 = (DateTime)target2["EndDate"];
		if (dateTime2 != dateTime && dateTime3 != dateTime4)
		{
			if (!(dateTime2 <= dateTime3))
			{
				return !(dateTime4 <= dateTime);
			}
			return false;
		}
		return false;
	}

	private static IEnumerable<SPItem> QueryPossibleConflictItems(SPList list, DateTime begin, DateTime end, object objValues)
	{
		SPFieldLookupValueCollection sPFieldLookupValueCollection = objValues as SPFieldLookupValueCollection;
		if (sPFieldLookupValueCollection == null)
		{
			sPFieldLookupValueCollection = new SPFieldLookupValueCollection(objValues.ToString());
		}
		List<int> list2 = new List<int>();
		foreach (SPFieldLookupValue item in sPFieldLookupValueCollection)
		{
			list2.Add(item.LookupId);
		}
		CalendarItemRetriever calendarItemRetriever = new CalendarItemRetriever();
		calendarItemRetriever.SetFilterResources(list2);
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><DateRangesOverlap><FieldRef Name=\"EventDate\" /><FieldRef Name=\"EndDate\" /> <FieldRef Name=\"RecurrenceID\" /><Value Type=\"DateTime\"><Month /></Value></DateRangesOverlap></Where>";
		sPQuery.ViewFields = "<FieldRef Name=\"EventDate\"/><FieldRef Name=\"EndDate\"/><FieldRef Name=\"fRecurrence\"/>";
		return calendarItemRetriever.RetrieveItems(list, sPQuery, begin, end, Settings.TimeZone);
	}
}
