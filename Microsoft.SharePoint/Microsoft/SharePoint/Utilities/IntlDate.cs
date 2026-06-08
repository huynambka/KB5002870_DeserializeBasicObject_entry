using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021AE RID: 8622
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class IntlDate
	{
		// Token: 0x060152FB RID: 86779 RVA: 0x0082729A File Offset: 0x0082549A
		public IntlDate(int year, int month, int day)
		{
			this.Init(year, month, day, SPCalendarType.Gregorian);
		}

		// Token: 0x060152FC RID: 86780 RVA: 0x008272AC File Offset: 0x008254AC
		public IntlDate(int year, int month, int day, SPCalendarType calendarType)
		{
			this.Init(year, month, day, calendarType);
		}

		// Token: 0x060152FD RID: 86781 RVA: 0x008272BF File Offset: 0x008254BF
		public IntlDate(int year, int month, int day, int era, SPCalendarType calendarType)
		{
			this.Init(year, month, day, era, calendarType);
		}

		// Token: 0x060152FE RID: 86782 RVA: 0x008272D4 File Offset: 0x008254D4
		public IntlDate(int julianDay)
		{
			this.Init(julianDay, SPCalendarType.Gregorian);
		}

		// Token: 0x060152FF RID: 86783 RVA: 0x008272E4 File Offset: 0x008254E4
		public IntlDate(int julianDay, SPCalendarType calendarType)
		{
			this.Init(julianDay, calendarType);
		}

		// Token: 0x170064DE RID: 25822
		// (get) Token: 0x06015300 RID: 86784 RVA: 0x008272F4 File Offset: 0x008254F4
		// (set) Token: 0x06015301 RID: 86785 RVA: 0x008272FC File Offset: 0x008254FC
		public int Year
		{
			get
			{
				return this.m_Year;
			}
			set
			{
				this.Init(value, this.m_Month, this.m_Day, this.m_CalendarType);
			}
		}

		// Token: 0x170064DF RID: 25823
		// (get) Token: 0x06015302 RID: 86786 RVA: 0x00827317 File Offset: 0x00825517
		// (set) Token: 0x06015303 RID: 86787 RVA: 0x0082731F File Offset: 0x0082551F
		public int Month
		{
			get
			{
				return this.m_Month;
			}
			set
			{
				this.Init(this.m_Year, value, this.m_Day, this.m_CalendarType);
			}
		}

		// Token: 0x170064E0 RID: 25824
		// (get) Token: 0x06015304 RID: 86788 RVA: 0x0082733A File Offset: 0x0082553A
		// (set) Token: 0x06015305 RID: 86789 RVA: 0x00827342 File Offset: 0x00825542
		public int Day
		{
			get
			{
				return this.m_Day;
			}
			set
			{
				this.Init(this.m_Year, this.m_Month, value, this.m_CalendarType);
			}
		}

		// Token: 0x170064E1 RID: 25825
		// (get) Token: 0x06015306 RID: 86790 RVA: 0x0082735D File Offset: 0x0082555D
		// (set) Token: 0x06015307 RID: 86791 RVA: 0x00827365 File Offset: 0x00825565
		public int Era
		{
			get
			{
				return this.m_Era;
			}
			set
			{
				this.Init(this.m_Year, this.m_Month, this.m_Day, value, this.m_CalendarType);
			}
		}

		// Token: 0x170064E2 RID: 25826
		// (get) Token: 0x06015308 RID: 86792 RVA: 0x00827386 File Offset: 0x00825586
		// (set) Token: 0x06015309 RID: 86793 RVA: 0x0082738E File Offset: 0x0082558E
		public int JDay
		{
			get
			{
				return this.m_Jday;
			}
			set
			{
				this.Init(value, this.m_CalendarType);
			}
		}

		// Token: 0x170064E3 RID: 25827
		// (get) Token: 0x0601530A RID: 86794 RVA: 0x0082739D File Offset: 0x0082559D
		// (set) Token: 0x0601530B RID: 86795 RVA: 0x008273A5 File Offset: 0x008255A5
		public SPCalendarType CalendarType
		{
			get
			{
				return this.m_CalendarType;
			}
			set
			{
				this.Init(this.m_Jday, value);
			}
		}

		// Token: 0x0601530C RID: 86796 RVA: 0x008273B4 File Offset: 0x008255B4
		public bool IsYearLeap()
		{
			return SPIntlCal.IsLocalYearLeap(this.m_CalendarType, this.m_Year);
		}

		// Token: 0x0601530D RID: 86797 RVA: 0x008273C8 File Offset: 0x008255C8
		public int MonthsInYear()
		{
			SimpleDate simpleDate = new SimpleDate(this.m_Year, this.m_Month, this.m_Day, this.m_Era);
			return SPIntlCal.MonthsInLocalYear(this.m_CalendarType, ref simpleDate);
		}

		// Token: 0x0601530E RID: 86798 RVA: 0x00827408 File Offset: 0x00825608
		public int DaysInMonth()
		{
			SimpleDate simpleDate = new SimpleDate(this.m_Year, this.m_Month, this.m_Day, this.m_Era);
			return SPIntlCal.DaysInLocalMonth(this.m_CalendarType, ref simpleDate);
		}

		// Token: 0x170064E4 RID: 25828
		// (get) Token: 0x0601530F RID: 86799 RVA: 0x00827446 File Offset: 0x00825646
		public int DayOfWeek
		{
			get
			{
				return (this.m_Jday + 1) % 7;
			}
		}

		// Token: 0x06015310 RID: 86800 RVA: 0x00827452 File Offset: 0x00825652
		public void AddDays(int days)
		{
			this.JDay += days;
		}

		// Token: 0x06015311 RID: 86801 RVA: 0x00827462 File Offset: 0x00825662
		internal void Init(int year, int month, int day, SPCalendarType calendarType)
		{
			this.Init(year, month, day, 1, calendarType);
		}

		// Token: 0x06015312 RID: 86802 RVA: 0x00827470 File Offset: 0x00825670
		internal void Init(int year, int month, int day, int era, SPCalendarType calendarType)
		{
			this.m_Year = year;
			this.m_Month = month;
			this.m_Day = day;
			this.m_Era = era;
			this.m_CalendarType = calendarType;
			SimpleDate simpleDate = new SimpleDate(this.m_Year, this.m_Month, this.m_Day, this.m_Era);
			if (!SPIntlCal.IsLocalDateValid(calendarType, ref simpleDate))
			{
				throw new ArgumentOutOfRangeException();
			}
			this.m_Jday = SPIntlCal.LocalToJulianDay(this.m_CalendarType, ref simpleDate);
		}

		// Token: 0x06015313 RID: 86803 RVA: 0x008274EC File Offset: 0x008256EC
		internal void Init(int julianDay, SPCalendarType calendarType)
		{
			SimpleDate simpleDate = new SimpleDate(0, 0, 0);
			SPIntlCal.JulianDayToLocal(calendarType, julianDay, ref simpleDate);
			this.m_Year = simpleDate.Year;
			this.m_Month = simpleDate.Month;
			this.m_Day = simpleDate.Day;
			this.m_Era = simpleDate.Era;
			this.m_CalendarType = calendarType;
			this.m_Jday = julianDay;
		}

		// Token: 0x0400DC27 RID: 56359
		private int m_Year;

		// Token: 0x0400DC28 RID: 56360
		private int m_Month;

		// Token: 0x0400DC29 RID: 56361
		private int m_Day;

		// Token: 0x0400DC2A RID: 56362
		private int m_Era;

		// Token: 0x0400DC2B RID: 56363
		private int m_Jday;

		// Token: 0x0400DC2C RID: 56364
		private SPCalendarType m_CalendarType;
	}
}
