using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021A0 RID: 8608
	internal class SPHebrewCalendar : ISPCalendar
	{
		// Token: 0x0601529B RID: 86683 RVA: 0x00825162 File Offset: 0x00823362
		public SPHebrewCalendar()
		{
			this._myImpl = new HebrewCalendarImpl();
		}

		// Token: 0x0601529C RID: 86684 RVA: 0x00825175 File Offset: 0x00823375
		public virtual bool IsSupportedYear(int year)
		{
			return SPCalendarUtil.IsYearInRange(year, 5361, 5999);
		}

		// Token: 0x0601529D RID: 86685 RVA: 0x00825187 File Offset: 0x00823387
		public virtual bool IsSupportedMonth(int year, int month)
		{
			return SPCalendarUtil.IsYearMonthInRange(year, month, 5361, 5, 5999, 13) && month >= 1 && month <= this._myImpl.MonthsInYear(year);
		}

		// Token: 0x0601529E RID: 86686 RVA: 0x008251B8 File Offset: 0x008233B8
		public virtual bool IsSupportedDate(ref SimpleDate di)
		{
			return SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 5361, 5, 1, 5999, 13, 30) && di.Month >= 1 && di.Month <= this._myImpl.MonthsInYear(di.Year);
		}

		// Token: 0x0601529F RID: 86687 RVA: 0x00825215 File Offset: 0x00823415
		public virtual bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			return this.IsSupportedDate(ref di) && di.Day > 0 && (di.Day < 29 || di.Day <= this.DaysInMonth(ref di));
		}

		// Token: 0x060152A0 RID: 86688 RVA: 0x00825249 File Offset: 0x00823449
		public virtual bool IsSupportedJulianDay(int JDay)
		{
			return JDay >= 3 && JDay <= 233296;
		}

		// Token: 0x060152A1 RID: 86689 RVA: 0x0082525C File Offset: 0x0082345C
		public virtual int DateToJulianDay(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			if (!this.IsSupportedDate(ref di))
			{
				throw new ArgumentOutOfRangeException();
			}
			return this._myImpl.DateToJulianDay(di.Year, di.Month, di.Day);
		}

		// Token: 0x060152A2 RID: 86690 RVA: 0x0082528A File Offset: 0x0082348A
		public virtual void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			di.Year = 0;
			if (!this.IsSupportedJulianDay(jDay))
			{
				throw new ArgumentOutOfRangeException();
			}
			this._myImpl.JulianDayToDate(jDay, ref di);
		}

		// Token: 0x060152A3 RID: 86691 RVA: 0x008252AF File Offset: 0x008234AF
		public virtual bool IsYearLeap(int year)
		{
			return this._myImpl.MonthsInYear(year) == 13;
		}

		// Token: 0x060152A4 RID: 86692 RVA: 0x008252C1 File Offset: 0x008234C1
		public virtual bool IsYearLeap(int year, int era)
		{
			return this.IsYearLeap(year);
		}

		// Token: 0x060152A5 RID: 86693 RVA: 0x008252CA File Offset: 0x008234CA
		public virtual int MonthsInYear(ref SimpleDate di)
		{
			if (!this.IsSupportedYear(di.Year))
			{
				throw new ArgumentOutOfRangeException();
			}
			return this._myImpl.MonthsInYear(di.Year);
		}

		// Token: 0x060152A6 RID: 86694 RVA: 0x008252F1 File Offset: 0x008234F1
		public virtual int DaysInMonth(ref SimpleDate di)
		{
			if (!this.IsSupportedMonth(di.Year, di.Month))
			{
				throw new ArgumentOutOfRangeException();
			}
			return this._myImpl.DaysInMonth(di.Year, di.Month);
		}

		// Token: 0x060152A7 RID: 86695 RVA: 0x00825324 File Offset: 0x00823524
		public virtual int DaysInMonth(ref SimpleDate di, int iAdvance)
		{
			return this.DaysInMonth(ref di);
		}

		// Token: 0x060152A8 RID: 86696 RVA: 0x0082532D File Offset: 0x0082352D
		public int GetEraOffset(int era)
		{
			return 0;
		}

		// Token: 0x060152A9 RID: 86697 RVA: 0x00825330 File Offset: 0x00823530
		public virtual int GetEraJulianDay(int era)
		{
			return 1;
		}

		// Token: 0x0400DC10 RID: 56336
		private HebrewCalendarImpl _myImpl;
	}
}
