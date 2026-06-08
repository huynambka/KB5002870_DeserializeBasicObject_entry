using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D79 RID: 3449
	internal class OverbookChecker
	{
		// Token: 0x060094A3 RID: 38051 RVA: 0x003FC547 File Offset: 0x003FA747
		internal static bool IsOverbook(SPList list, SPItem target, bool isTargetRecurrence)
		{
			return OverbookChecker.IsOverbook(list, null, target, isTargetRecurrence, false);
		}

		// Token: 0x060094A4 RID: 38052 RVA: 0x003FC553 File Offset: 0x003FA753
		internal static bool IsOverbook(SPList list, string currentId, SPItem target, bool isTargetRecurrence)
		{
			return OverbookChecker.IsOverbook(list, currentId, target, isTargetRecurrence, true);
		}

		// Token: 0x060094A5 RID: 38053 RVA: 0x003FC5BC File Offset: 0x003FA7BC
		private static bool IsOverbook(SPList list, string currentId, SPItem target, bool isTargetRecurrence, bool edit)
		{
			bool flag = false;
			if (edit && (SPUtility.IsInstanceID(currentId) || SPUtility.IsExceptionID(currentId)))
			{
				flag = true;
			}
			DateTime dateTime = ((DateTime)target["EventDate"]).AddDays(-1.0);
			DateTime dateTime2 = dateTime.AddMonths(6);
			IEnumerable<SPItem> enumerable = OverbookChecker.QueryPossibleConflictItems(list, dateTime, dateTime2, target["Facilities"]);
			if (enumerable.Count<SPItem>() == 0)
			{
				return false;
			}
			if (edit && !flag)
			{
				int id = Convert.ToInt32(currentId, CultureInfo.InvariantCulture);
				enumerable = enumerable.Where<SPItem>((SPItem listitem) => Convert.ToInt32(listitem["MasterSeriesItemID"]) != id && listitem.ID != id);
			}
			if (flag)
			{
				enumerable = enumerable.Where<SPItem>((SPItem listitem) => Convert.ToString(listitem["ID"]) != currentId);
			}
			IEnumerable<SPItem> enumerable2 = new SPItem[] { target };
			if (isTargetRecurrence)
			{
				enumerable2 = RecurrenceItemExpander.Expand(enumerable2, null, dateTime, dateTime2, "EventDate", "EndDate", OverbookChecker.Settings.TimeZone);
			}
			foreach (SPItem spitem in enumerable2)
			{
				foreach (SPItem spitem2 in enumerable)
				{
					if (OverbookChecker.IsOverlapped(spitem, spitem2))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x17002CA3 RID: 11427
		// (get) Token: 0x060094A6 RID: 38054 RVA: 0x003FC764 File Offset: 0x003FA964
		private static SPRegionalSettings Settings
		{
			get
			{
				return SPContext.Current.RegionalSettings;
			}
		}

		// Token: 0x060094A7 RID: 38055 RVA: 0x003FC770 File Offset: 0x003FA970
		private static bool IsOverlapped(SPItem target1, SPItem target2)
		{
			DateTime dateTime = (DateTime)target1["EventDate"];
			DateTime dateTime2 = (DateTime)target1["EndDate"];
			DateTime dateTime3 = (DateTime)target2["EventDate"];
			DateTime dateTime4 = (DateTime)target2["EndDate"];
			return dateTime2 != dateTime && dateTime3 != dateTime4 && !(dateTime2 <= dateTime3) && !(dateTime4 <= dateTime);
		}

		// Token: 0x060094A8 RID: 38056 RVA: 0x003FC7EC File Offset: 0x003FA9EC
		private static IEnumerable<SPItem> QueryPossibleConflictItems(SPList list, DateTime begin, DateTime end, object objValues)
		{
			SPFieldLookupValueCollection spfieldLookupValueCollection = objValues as SPFieldLookupValueCollection;
			if (spfieldLookupValueCollection == null)
			{
				spfieldLookupValueCollection = new SPFieldLookupValueCollection(objValues.ToString());
			}
			List<int> list2 = new List<int>();
			foreach (SPFieldLookupValue spfieldLookupValue in spfieldLookupValueCollection)
			{
				list2.Add(spfieldLookupValue.LookupId);
			}
			CalendarItemRetriever calendarItemRetriever = new CalendarItemRetriever();
			calendarItemRetriever.SetFilterResources(list2);
			return calendarItemRetriever.RetrieveItems(list, new SPQuery
			{
				Query = "<Where><DateRangesOverlap><FieldRef Name=\"EventDate\" /><FieldRef Name=\"EndDate\" /> <FieldRef Name=\"RecurrenceID\" /><Value Type=\"DateTime\"><Month /></Value></DateRangesOverlap></Where>",
				ViewFields = "<FieldRef Name=\"EventDate\"/><FieldRef Name=\"EndDate\"/><FieldRef Name=\"fRecurrence\"/>"
			}, begin, end, OverbookChecker.Settings.TimeZone);
		}

		// Token: 0x04005299 RID: 21145
		private const int RANGE_CHECK_MONTH = 6;
	}
}
