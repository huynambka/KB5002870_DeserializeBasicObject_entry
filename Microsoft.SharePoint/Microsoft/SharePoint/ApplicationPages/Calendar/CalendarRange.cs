using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D7A RID: 3450
	internal abstract class CalendarRange
	{
		// Token: 0x060094AA RID: 38058 RVA: 0x003FC8A8 File Offset: 0x003FAAA8
		internal static CalendarRange CreateRange(string viewType, DateOptions dateOpt)
		{
			if (viewType != null)
			{
				if (viewType == "weekgroup" || viewType == "week")
				{
					return new WeeklyRange(dateOpt, dateOpt.SelectedDate);
				}
				if (viewType == "daygroup" || viewType == "day")
				{
					return new DailyRange(dateOpt, dateOpt.SelectedDate);
				}
			}
			return new MonthlyRange(dateOpt, dateOpt.SelectedDate);
		}

		// Token: 0x060094AB RID: 38059 RVA: 0x003FC918 File Offset: 0x003FAB18
		internal static CalendarRange CreateRange(string viewScope, string selectedDate)
		{
			SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
			SPCalendarType calendarType = (SPCalendarType)regionalSettings.CalendarType;
			string text = regionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture);
			string text2 = SPUtility.BitsToString(regionalSettings.WorkDays, 7);
			string text3 = regionalSettings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture);
			string text4 = regionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture);
			string text5 = SPUtility.GetTimeSpanFromTimeZone(regionalSettings.TimeZone).ToString();
			DateOptions dateOptions = new DateOptions(text, calendarType, text2, text3, text4, text5, selectedDate);
			return CalendarRange.CreateRange(viewScope, dateOptions);
		}

		// Token: 0x060094AC RID: 38060 RVA: 0x003FC9BA File Offset: 0x003FABBA
		protected CalendarRange(DateOptions dateOpt, SimpleDate selectedDate)
		{
			this.m_DateOptions = dateOpt;
			this.m_SelectedDate = selectedDate;
		}

		// Token: 0x17002CA4 RID: 11428
		// (get) Token: 0x060094AD RID: 38061 RVA: 0x003FC9D0 File Offset: 0x003FABD0
		internal SimpleDate StartDate
		{
			get
			{
				return this.m_startDate;
			}
		}

		// Token: 0x17002CA5 RID: 11429
		// (get) Token: 0x060094AE RID: 38062 RVA: 0x003FC9D8 File Offset: 0x003FABD8
		internal SimpleDate EndDate
		{
			get
			{
				return this.m_endDate;
			}
		}

		// Token: 0x17002CA6 RID: 11430
		// (get) Token: 0x060094AF RID: 38063 RVA: 0x003FC9E0 File Offset: 0x003FABE0
		internal int StartJulianDay
		{
			get
			{
				return this.m_jdayStart;
			}
		}

		// Token: 0x17002CA7 RID: 11431
		// (get) Token: 0x060094B0 RID: 38064 RVA: 0x003FC9E8 File Offset: 0x003FABE8
		internal int EndJulianDay
		{
			get
			{
				return this.m_jdayEnd;
			}
		}

		// Token: 0x0400529A RID: 21146
		protected DateOptions m_DateOptions;

		// Token: 0x0400529B RID: 21147
		protected SimpleDate m_SelectedDate;

		// Token: 0x0400529C RID: 21148
		protected SimpleDate m_startDate;

		// Token: 0x0400529D RID: 21149
		protected SimpleDate m_endDate;

		// Token: 0x0400529E RID: 21150
		protected int m_jdayStart;

		// Token: 0x0400529F RID: 21151
		protected int m_jdayEnd;
	}
}
