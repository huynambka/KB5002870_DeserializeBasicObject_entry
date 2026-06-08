using System;
using System.Collections.Specialized;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034E0 RID: 13536
	internal sealed class TimeCardContext
	{
		// Token: 0x0601F8F0 RID: 129264 RVA: 0x00AF604C File Offset: 0x00AF424C
		public TimeCardContext(string absPath, NameValueCollection querys)
		{
			this.m_querys = querys;
			this.m_absPath = absPath;
		}

		// Token: 0x0601F8F1 RID: 129265 RVA: 0x00AF6064 File Offset: 0x00AF4264
		public DateTime QueryDate()
		{
			string text = this.m_querys["GbwSelectedDate"];
			if (string.IsNullOrEmpty(text))
			{
				return DateTime.Now;
			}
			DateTime dateTime2;
			try
			{
				long num = Convert.ToInt64(text, CultureInfo.InvariantCulture);
				DateTime dateTime = new DateTime(num);
				dateTime2 = dateTime;
			}
			catch (FormatException)
			{
				dateTime2 = DateTime.Now;
			}
			return dateTime2;
		}

		// Token: 0x1700A24B RID: 41547
		// (get) Token: 0x0601F8F2 RID: 129266 RVA: 0x00AF60C4 File Offset: 0x00AF42C4
		public DateTime NextMonth
		{
			get
			{
				return this.AddMonth(1);
			}
		}

		// Token: 0x1700A24C RID: 41548
		// (get) Token: 0x0601F8F3 RID: 129267 RVA: 0x00AF60CD File Offset: 0x00AF42CD
		public DateTime PrevMonth
		{
			get
			{
				return this.AddMonth(-1);
			}
		}

		// Token: 0x1700A24D RID: 41549
		// (get) Token: 0x0601F8F4 RID: 129268 RVA: 0x00AF60D8 File Offset: 0x00AF42D8
		public string NextMonthQuery
		{
			get
			{
				string text = GroupBoardUtility.BuildQueryString(this.m_querys);
				return GroupBoardUtility.SetQueryString(text, "GbwSelectedDate", this.NextMonth.Ticks.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x1700A24E RID: 41550
		// (get) Token: 0x0601F8F5 RID: 129269 RVA: 0x00AF611C File Offset: 0x00AF431C
		public string PrevMonthQuery
		{
			get
			{
				string text = GroupBoardUtility.BuildQueryString(this.m_querys);
				return GroupBoardUtility.SetQueryString(text, "GbwSelectedDate", this.PrevMonth.Ticks.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x1700A24F RID: 41551
		// (get) Token: 0x0601F8F6 RID: 129270 RVA: 0x00AF615D File Offset: 0x00AF435D
		public bool IsDataSheetView
		{
			get
			{
				return this.m_absPath.EndsWith("PersonalViews.aspx", StringComparison.Ordinal);
			}
		}

		// Token: 0x1700A250 RID: 41552
		// (get) Token: 0x0601F8F7 RID: 129271 RVA: 0x00AF6170 File Offset: 0x00AF4370
		public Guid ViewId
		{
			get
			{
				if (!this.IsDataSheetView || this.m_querys == null || string.IsNullOrEmpty(this.m_querys["ShowWebPart"]))
				{
					return Guid.Empty;
				}
				return new Guid(this.m_querys["ShowWebPart"]);
			}
		}

		// Token: 0x0601F8F8 RID: 129272 RVA: 0x00AF61C0 File Offset: 0x00AF43C0
		private DateTime AddMonth(int months)
		{
			DateOptions dateOptions = SPContext.Current.RegionalSettings.DateOptions;
			DateTime dateTime = this.QueryDate();
			SimpleDate simpleDate = new SimpleDate(dateTime.Year, dateTime.Month, dateTime.Day);
			if (dateOptions.CalendarType != SPCalendarType.Gregorian)
			{
				int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
				SPIntlCal.JulianDayToLocal(dateOptions.CalendarType, num, ref simpleDate, dateOptions.HijriAdjustment);
			}
			simpleDate = dateOptions.AddMonths(simpleDate, months);
			if (dateOptions.CalendarType != SPCalendarType.Gregorian)
			{
				int num2 = SPIntlCal.LocalToJulianDay(dateOptions.CalendarType, ref simpleDate);
				SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num2, ref simpleDate);
			}
			return new DateTime(simpleDate.Year, simpleDate.Month, simpleDate.Day);
		}

		// Token: 0x04019DFD RID: 105981
		private NameValueCollection m_querys;

		// Token: 0x04019DFE RID: 105982
		private string m_absPath;
	}
}
