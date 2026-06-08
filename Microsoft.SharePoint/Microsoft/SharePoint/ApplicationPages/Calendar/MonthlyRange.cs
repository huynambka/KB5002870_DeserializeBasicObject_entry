using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D7D RID: 3453
	internal class MonthlyRange : CalendarRange
	{
		// Token: 0x060094B7 RID: 38071 RVA: 0x003FCCA4 File Offset: 0x003FAEA4
		public MonthlyRange(DateOptions dateOpt, SimpleDate selectedDate)
			: base(dateOpt, selectedDate)
		{
			this.InitMonthRange();
		}

		// Token: 0x17002CA9 RID: 11433
		// (get) Token: 0x060094B8 RID: 38072 RVA: 0x003FCCB4 File Offset: 0x003FAEB4
		public int WeekCount
		{
			get
			{
				return this.m_totalDays / 7;
			}
		}

		// Token: 0x060094B9 RID: 38073 RVA: 0x003FCCC0 File Offset: 0x003FAEC0
		public void AdjustCurrentDate(ref SimpleDate dateCur, int iweek, int iday)
		{
			if (7 * iweek + iday == this.m_preDays)
			{
				dateCur = this.m_SelectedDate;
				dateCur.Day = 1;
				return;
			}
			if (7 * iweek + iday == this.m_preDays + this.m_MonthDays)
			{
				dateCur = this.m_endDate;
				dateCur.Day = 1;
			}
		}

		// Token: 0x060094BA RID: 38074 RVA: 0x003FCD18 File Offset: 0x003FAF18
		public void InitMonthRange()
		{
			this.m_MonthDays = SPIntlCal.DaysInLocalMonth(this.m_DateOptions.CalendarType, ref this.m_SelectedDate, this.m_DateOptions.HijriAdjustment);
			this.m_startDate = this.m_SelectedDate;
			this.m_startDate.Day = 1;
			int num = SPIntlCal.LocalToJulianDay(this.m_DateOptions.CalendarType, ref this.m_startDate, this.m_DateOptions.HijriAdjustment);
			int num2 = (num + 1) % 7;
			int firstDayOfWeek = this.m_DateOptions.FirstDayOfWeek;
			this.m_preDays = 0;
			this.m_jdayStart = num;
			if (num2 != firstDayOfWeek)
			{
				this.m_preDays = (num2 - firstDayOfWeek + 7) % 7;
				this.m_jdayStart -= this.m_preDays;
				try
				{
					SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, this.m_jdayStart, ref this.m_startDate, this.m_DateOptions.HijriAdjustment);
				}
				catch (ArgumentOutOfRangeException)
				{
					this.m_startDate.Year = -1;
				}
			}
			this.m_totalDays = 7 * ((this.m_MonthDays + this.m_preDays + 6) / 7);
			this.m_jdayEnd = this.m_jdayStart + this.m_totalDays - 1;
			this.m_endDate = this.m_SelectedDate;
			try
			{
				SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, this.m_jdayEnd, ref this.m_endDate, this.m_DateOptions.HijriAdjustment);
			}
			catch (ArgumentOutOfRangeException)
			{
				this.m_endDate.Year = -1;
			}
		}

		// Token: 0x040052A3 RID: 21155
		private int m_preDays;

		// Token: 0x040052A4 RID: 21156
		private int m_totalDays;

		// Token: 0x040052A5 RID: 21157
		private int m_MonthDays;
	}
}
