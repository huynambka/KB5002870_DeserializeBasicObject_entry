using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal static class CalendarInstanceQuery
{
	private const string EXCEPTION_QUERY = "<Where><Eq><FieldRef Name=\"MasterSeriesItemID\" /><Value Type=\"Integer\">{0}</Value></Eq></Where>";

	private const string INSTANCE_QUERY = "<Where><And><In><FieldRef Name=\"ID\" /><Values>{3}</Values></In><DateRangesOverlap><FieldRef Name=\"{0}\"></FieldRef><FieldRef Name=\"{1}\"></FieldRef><FieldRef Name=\"{2}\"></FieldRef><Value Type=\"DateTime\"><Month></Month></Value></DateRangesOverlap></And></Where>";

	private const string VALUE_CONDITION = "<Value Type=\"Integer\">{0}</Value>";

	internal static SPListItem Retrieve(SPList list, string recurId)
	{
		if (string.IsNullOrEmpty(recurId))
		{
			throw new ArgumentException();
		}
		int num = Convert.ToInt32(SPUtility.GetID(recurId), CultureInfo.InvariantCulture);
		bool flag = SPUtility.IsExceptionID(recurId);
		SPWeb parentWeb = list.ParentWeb;
		SPQuery sPQuery = new SPQuery();
		SPFieldCollection fields = list.Fields;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("<Value Type=\"Integer\">{0}</Value>", num);
		if (flag)
		{
			int num2 = recurId.IndexOf(".1.", StringComparison.Ordinal);
			if (num2 != -1)
			{
				int num3 = Convert.ToInt32(recurId.Substring(num2 + 3), CultureInfo.InvariantCulture);
				stringBuilder.AppendFormat("<Value Type=\"Integer\">{0}</Value>", num3);
			}
		}
		else
		{
			foreach (int item in QueryExceptionIds(list, num))
			{
				stringBuilder.AppendFormat("<Value Type=\"Integer\">{0}</Value>", item);
			}
		}
		string text = "EventDate";
		string text2 = "EndDate";
		string text3 = "RecurrenceID";
		try
		{
			text = fields[SPBuiltInFieldId.StartDate].InternalName;
		}
		catch (ArgumentException)
		{
		}
		try
		{
			text2 = fields[SPBuiltInFieldId.EndDate].InternalName;
		}
		catch (ArgumentException)
		{
		}
		try
		{
			text3 = fields[SPBuiltInFieldId.RecurrenceID].InternalName;
		}
		catch (ArgumentException)
		{
		}
		sPQuery.ViewAttributes = " Type=\"CALENDAR\" RecurrenceRowset=\"TRUE\" ";
		sPQuery.MeetingInstanceId = -2;
		sPQuery.RowLimit = 2147483647u;
		sPQuery.ExpandRecurrence = true;
		if (flag)
		{
			try
			{
				SPListItem itemById = list.GetItemById(num);
				object obj = itemById[text];
				object obj2 = itemById["MasterSeriesItemID"];
				if (obj != null && obj2 != null)
				{
					DateTime dateTime = (DateTime)obj;
					string bstrValue = string.Format(CultureInfo.InvariantCulture, "{0:d4}-{1:d2}-{2:d2}", new object[3] { dateTime.Year, dateTime.Month, dateTime.Day });
					parentWeb.Request.SetVar(parentWeb.Url, "CalendarDate", bstrValue);
					parentWeb.Request.SetVar(parentWeb.Url, "MasterSeriesItemID", ((int)obj2).ToString(CultureInfo.InvariantCulture));
				}
			}
			catch (ArgumentException)
			{
			}
			catch (FormatException)
			{
			}
		}
		else
		{
			string text4 = recurId.Substring(recurId.LastIndexOf(".", StringComparison.Ordinal));
			parentWeb.Request.SetVar(parentWeb.Url, "CalendarDate", string.Format(CultureInfo.InvariantCulture, text4.Substring(1, text4.IndexOf("T", StringComparison.Ordinal) - 1)));
		}
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "<Where><And><In><FieldRef Name=\"ID\" /><Values>{3}</Values></In><DateRangesOverlap><FieldRef Name=\"{0}\"></FieldRef><FieldRef Name=\"{1}\"></FieldRef><FieldRef Name=\"{2}\"></FieldRef><Value Type=\"DateTime\"><Month></Month></Value></DateRangesOverlap></And></Where>", text, text2, text3, stringBuilder.ToString());
		SPListItemCollection items = list.GetItems(sPQuery);
		if (items.Count == 0)
		{
			throw new SPException(SPResource.GetString("ItemGone"));
		}
		int num4 = 0;
		int count = items.Count;
		for (num4 = 0; num4 < count; num4++)
		{
			if (items[num4].RecurrenceID == recurId)
			{
				return items[num4];
			}
		}
		throw new SPException(SPResource.GetString("ItemGone"));
	}

	private static IEnumerable<int> QueryExceptionIds(SPList list, int masterId)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.RowLimit = 2147483647u;
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "<Where><Eq><FieldRef Name=\"MasterSeriesItemID\" /><Value Type=\"Integer\">{0}</Value></Eq></Where>", new object[1] { masterId });
		return from SPItem item in list.GetItems(sPQuery)
			select item.ID;
	}
}
