using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D96 RID: 3478
	internal static class CalendarInstanceQuery
	{
		// Token: 0x060095F8 RID: 38392 RVA: 0x00404748 File Offset: 0x00402948
		internal static SPListItem Retrieve(SPList list, string recurId)
		{
			if (string.IsNullOrEmpty(recurId))
			{
				throw new ArgumentException();
			}
			int num = Convert.ToInt32(SPUtility.GetID(recurId), CultureInfo.InvariantCulture);
			bool flag = SPUtility.IsExceptionID(recurId);
			SPWeb parentWeb = list.ParentWeb;
			SPQuery spquery = new SPQuery();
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
				foreach (int num4 in CalendarInstanceQuery.QueryExceptionIds(list, num))
				{
					stringBuilder.AppendFormat("<Value Type=\"Integer\">{0}</Value>", num4);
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
			spquery.ViewAttributes = " Type=\"CALENDAR\" RecurrenceRowset=\"TRUE\" ";
			spquery.MeetingInstanceId = -2;
			spquery.RowLimit = 2147483647U;
			spquery.ExpandRecurrence = true;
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
						string text4 = string.Format(CultureInfo.InvariantCulture, "{0:d4}-{1:d2}-{2:d2}", new object[] { dateTime.Year, dateTime.Month, dateTime.Day });
						parentWeb.Request.SetVar(parentWeb.Url, "CalendarDate", text4);
						parentWeb.Request.SetVar(parentWeb.Url, "MasterSeriesItemID", ((int)obj2).ToString(CultureInfo.InvariantCulture));
					}
					goto IL_0283;
				}
				catch (ArgumentException)
				{
					goto IL_0283;
				}
				catch (FormatException)
				{
					goto IL_0283;
				}
			}
			string text5 = recurId.Substring(recurId.LastIndexOf(".", StringComparison.Ordinal));
			parentWeb.Request.SetVar(parentWeb.Url, "CalendarDate", string.Format(CultureInfo.InvariantCulture, text5.Substring(1, text5.IndexOf("T", StringComparison.Ordinal) - 1), new object[0]));
			IL_0283:
			spquery.Query = string.Format(CultureInfo.InvariantCulture, "<Where><And><In><FieldRef Name=\"ID\" /><Values>{3}</Values></In><DateRangesOverlap><FieldRef Name=\"{0}\"></FieldRef><FieldRef Name=\"{1}\"></FieldRef><FieldRef Name=\"{2}\"></FieldRef><Value Type=\"DateTime\"><Month></Month></Value></DateRangesOverlap></And></Where>", new object[]
			{
				text,
				text2,
				text3,
				stringBuilder.ToString()
			});
			SPListItemCollection items = list.GetItems(spquery);
			if (items.Count == 0)
			{
				throw new SPException(SPResource.GetString("ItemGone", new object[0]));
			}
			int count = items.Count;
			for (int i = 0; i < count; i++)
			{
				if (items[i].RecurrenceID == recurId)
				{
					return items[i];
				}
			}
			throw new SPException(SPResource.GetString("ItemGone", new object[0]));
		}

		// Token: 0x060095F9 RID: 38393 RVA: 0x00404AE4 File Offset: 0x00402CE4
		private static IEnumerable<int> QueryExceptionIds(SPList list, int masterId)
		{
			return from SPItem item in list.GetItems(new SPQuery
				{
					RowLimit = 2147483647U,
					Query = string.Format(CultureInfo.InvariantCulture, "<Where><Eq><FieldRef Name=\"MasterSeriesItemID\" /><Value Type=\"Integer\">{0}</Value></Eq></Where>", new object[] { masterId })
				})
				select item.ID;
		}

		// Token: 0x0400537D RID: 21373
		private const string EXCEPTION_QUERY = "<Where><Eq><FieldRef Name=\"MasterSeriesItemID\" /><Value Type=\"Integer\">{0}</Value></Eq></Where>";

		// Token: 0x0400537E RID: 21374
		private const string INSTANCE_QUERY = "<Where><And><In><FieldRef Name=\"ID\" /><Values>{3}</Values></In><DateRangesOverlap><FieldRef Name=\"{0}\"></FieldRef><FieldRef Name=\"{1}\"></FieldRef><FieldRef Name=\"{2}\"></FieldRef><Value Type=\"DateTime\"><Month></Month></Value></DateRangesOverlap></And></Where>";

		// Token: 0x0400537F RID: 21375
		private const string VALUE_CONDITION = "<Value Type=\"Integer\">{0}</Value>";
	}
}
