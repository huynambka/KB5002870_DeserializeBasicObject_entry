using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034D2 RID: 13522
	internal sealed class Holidays : IHolidays
	{
		// Token: 0x0601F888 RID: 129160 RVA: 0x00AF4BB0 File Offset: 0x00AF2DB0
		public Holidays(IEnumerable holidayItems)
		{
			this.m_HolidaysItems = holidayItems;
		}

		// Token: 0x0601F889 RID: 129161 RVA: 0x00AF4BC0 File Offset: 0x00AF2DC0
		public static Holidays Create()
		{
			SPList holidaysList = GroupBoardUtility.GetHolidaysList();
			if (holidaysList == null)
			{
				return Holidays.CreateNullHolidays();
			}
			return Holidays.CreateWithListView(holidaysList, holidaysList.DefaultView);
		}

		// Token: 0x0601F88A RID: 129162 RVA: 0x00AF4BE8 File Offset: 0x00AF2DE8
		internal static Holidays CreateNullHolidays()
		{
			return new Holidays(new SPItem[0]);
		}

		// Token: 0x0601F88B RID: 129163 RVA: 0x00AF4BF8 File Offset: 0x00AF2DF8
		public static Holidays CreateWithViewId(string viewId)
		{
			SPList holidaysList = GroupBoardUtility.GetHolidaysList();
			if (holidaysList == null)
			{
				return Holidays.CreateNullHolidays();
			}
			return Holidays.CreateWithListViewId(holidaysList, viewId);
		}

		// Token: 0x0601F88C RID: 129164 RVA: 0x00AF4C1C File Offset: 0x00AF2E1C
		public static Holidays CreateWithViewId(SPListCollection lists, string viewId)
		{
			SPList splist = Holidays.TryGetHolidayList(lists);
			if (splist == null)
			{
				return Holidays.CreateNullHolidays();
			}
			return Holidays.CreateWithListViewId(splist, viewId);
		}

		// Token: 0x0601F88D RID: 129165 RVA: 0x00AF4C40 File Offset: 0x00AF2E40
		private static Holidays CreateWithListViewId(SPList holidays, string viewId)
		{
			SPView spview = holidays.TryGetView(new Guid(viewId));
			if (spview == null)
			{
				return Holidays.CreateNullHolidays();
			}
			return Holidays.CreateWithListView(holidays, spview);
		}

		// Token: 0x0601F88E RID: 129166 RVA: 0x00AF4C6C File Offset: 0x00AF2E6C
		public static SPList TryGetHolidayList(SPListCollection lists)
		{
			foreach (object obj in lists)
			{
				SPList splist = (SPList)obj;
				if (splist.BaseTemplate == SPListTemplateType.Holidays)
				{
					return splist;
				}
			}
			return null;
		}

		// Token: 0x0601F88F RID: 129167 RVA: 0x00AF4CD0 File Offset: 0x00AF2ED0
		public static Holidays CreateWithListView(SPList holidays, SPView filterView)
		{
			SPQuery spquery = new SPQuery(filterView);
			Holidays.EnsureField(filterView, spquery, "Title");
			Holidays.EnsureField(filterView, spquery, "V4HolidayDate");
			Holidays.EnsureField(filterView, spquery, "Category");
			return new Holidays(holidays.GetItems(spquery));
		}

		// Token: 0x0601F890 RID: 129168 RVA: 0x00AF4D14 File Offset: 0x00AF2F14
		private static void EnsureField(SPView filterView, SPQuery query, string fieldName)
		{
			if (!filterView.ViewFields.Exists(fieldName))
			{
				query.ViewFields = query.ViewFields + "<FieldRef Name=\"" + fieldName + "\"/>";
			}
		}

		// Token: 0x1700A234 RID: 41524
		// (get) Token: 0x0601F891 RID: 129169 RVA: 0x00AF4EE0 File Offset: 0x00AF30E0
		private IEnumerable<SPItem> HolidaysItems
		{
			get
			{
				foreach (object obj in this.m_HolidaysItems)
				{
					SPItem item = (SPItem)obj;
					yield return item;
				}
				yield break;
			}
		}

		// Token: 0x1700A235 RID: 41525
		// (get) Token: 0x0601F892 RID: 129170 RVA: 0x00AF4F00 File Offset: 0x00AF3100
		private Dictionary<DateTime, SPItem> HolidayDictionary
		{
			get
			{
				if (this.m_holidayDictionary == null)
				{
					this.m_holidayDictionary = new Dictionary<DateTime, SPItem>();
					foreach (SPItem spitem in this.HolidaysItems)
					{
						try
						{
							DateTime dateTime = Holidays.HolidayDate(spitem);
							if (!this.m_holidayDictionary.ContainsKey(dateTime))
							{
								this.m_holidayDictionary[dateTime] = spitem;
							}
						}
						catch (FormatException)
						{
						}
						catch (InvalidCastException)
						{
						}
					}
				}
				return this.m_holidayDictionary;
			}
		}

		// Token: 0x0601F893 RID: 129171 RVA: 0x00AF4FA4 File Offset: 0x00AF31A4
		private static DateTime HolidayDate(SPItem holiday)
		{
			return (DateTime)holiday["V4HolidayDate"];
		}

		// Token: 0x0601F894 RID: 129172 RVA: 0x00AF4FB6 File Offset: 0x00AF31B6
		public bool IsHoliday(DateTime dt)
		{
			return this.HolidayDictionary.ContainsKey(dt);
		}

		// Token: 0x0601F895 RID: 129173 RVA: 0x00AF4FC4 File Offset: 0x00AF31C4
		private static bool IsDayOfWeek(DateTime dt, DayOfWeek dow)
		{
			return dt.DayOfWeek == dow;
		}

		// Token: 0x0601F896 RID: 129174 RVA: 0x00AF4FD0 File Offset: 0x00AF31D0
		public static bool IsSunday(DateTime date)
		{
			return Holidays.IsDayOfWeek(date, DayOfWeek.Sunday);
		}

		// Token: 0x0601F897 RID: 129175 RVA: 0x00AF4FD9 File Offset: 0x00AF31D9
		public static bool IsSaturday(DateTime date)
		{
			return Holidays.IsDayOfWeek(date, DayOfWeek.Saturday);
		}

		// Token: 0x0601F898 RID: 129176 RVA: 0x00AF4FE4 File Offset: 0x00AF31E4
		public string HolidayName(DateTime dt)
		{
			if (this.HolidayDictionary.ContainsKey(dt))
			{
				SPItem spitem = this.HolidayDictionary[dt];
				return SPHttpUtility.HtmlEncode(spitem["Title"] as string);
			}
			return string.Empty;
		}

		// Token: 0x0601F899 RID: 129177 RVA: 0x00AF5028 File Offset: 0x00AF3228
		public string AllHolidays(DateTime dt, string stDelimiter)
		{
			string text = string.Empty;
			foreach (SPItem spitem in this.HolidaysItems)
			{
				try
				{
					if (Holidays.HolidayDate(spitem).Date == dt.Date)
					{
						if (!string.IsNullOrEmpty(text))
						{
							text += stDelimiter;
						}
						text += SPHttpUtility.HtmlEncode(spitem["Title"] as string);
					}
				}
				catch (FormatException)
				{
				}
				catch (InvalidCastException)
				{
				}
			}
			return text;
		}

		// Token: 0x0601F89A RID: 129178 RVA: 0x00AF50E0 File Offset: 0x00AF32E0
		public string AllHolidaysWithCategory(DateTime dt, string stDelimiter)
		{
			string text = string.Empty;
			foreach (SPItem spitem in this.HolidaysItems)
			{
				try
				{
					if (Holidays.HolidayDate(spitem).Date == dt.Date)
					{
						if (!string.IsNullOrEmpty(text))
						{
							text += stDelimiter;
						}
						text += SPHttpUtility.HtmlEncode(spitem["Title"] as string);
						text = text + " (" + SPHttpUtility.HtmlEncode(spitem["Category"] as string) + ")";
					}
				}
				catch (FormatException)
				{
				}
				catch (InvalidCastException)
				{
				}
			}
			return text;
		}

		// Token: 0x04019DDC RID: 105948
		private IEnumerable m_HolidaysItems;

		// Token: 0x04019DDD RID: 105949
		private Dictionary<DateTime, SPItem> m_holidayDictionary;
	}
}
