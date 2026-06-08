using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200219E RID: 8606
	internal class SPSakaCalendar : ISPCalendar
	{
		// Token: 0x0601527A RID: 86650 RVA: 0x00824CF8 File Offset: 0x00822EF8
		internal SPSakaCalendar()
		{
			this._myImpl = new SakaCalendarImpl();
		}

		// Token: 0x0601527B RID: 86651 RVA: 0x00824D0B File Offset: 0x00822F0B
		public virtual bool IsSupportedYear(int year)
		{
			return SPCalendarUtil.IsYearInRange(year, 1522, 3921);
		}

		// Token: 0x0601527C RID: 86652 RVA: 0x00824D1D File Offset: 0x00822F1D
		public virtual bool IsSupportedMonth(int year, int month)
		{
			return SPCalendarUtil.IsYearMonthInRange(year, month, 1522, 11, 3921, 9) && month >= 1 && month <= SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x0601527D RID: 86653 RVA: 0x00824D48 File Offset: 0x00822F48
		public virtual bool IsSupportedDate(ref SimpleDate di)
		{
			return SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 1522, 11, 1, 3921, 9, 30) && di.Month >= 1 && di.Month <= SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x0601527E RID: 86654 RVA: 0x00824D9A File Offset: 0x00822F9A
		public virtual bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			return this.IsSupportedDate(ref di) && di.Day > 0 && (di.Day < 29 || di.Day <= this.DaysInMonth(ref di));
		}

		// Token: 0x0601527F RID: 86655 RVA: 0x00824DCE File Offset: 0x00822FCE
		public virtual bool IsSupportedJulianDay(int JDay)
		{
			return JDay >= 20 && JDay <= 876205;
		}

		// Token: 0x06015280 RID: 86656 RVA: 0x00824DE2 File Offset: 0x00822FE2
		public virtual int DateToJulianDay(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			if (!this.IsSupportedDate(ref di))
			{
				throw new ArgumentOutOfRangeException();
			}
			return this._myImpl.DateToJulianDay(di.Year, di.Month, di.Day);
		}

		// Token: 0x06015281 RID: 86657 RVA: 0x00824E10 File Offset: 0x00823010
		public virtual void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			if (!this.IsSupportedJulianDay(jDay))
			{
				throw new ArgumentOutOfRangeException();
			}
			this._myImpl.JulianDayToDate(jDay, ref di);
		}

		// Token: 0x06015282 RID: 86658 RVA: 0x00824E2E File Offset: 0x0082302E
		public virtual int DaysInMonth(ref SimpleDate di)
		{
			if (!this.IsSupportedMonth(di.Year, di.Month))
			{
				throw new ArgumentOutOfRangeException();
			}
			return this._myImpl.DaysInMonth(di.Year, di.Month);
		}

		// Token: 0x06015283 RID: 86659 RVA: 0x00824E61 File Offset: 0x00823061
		public virtual int DaysInMonth(ref SimpleDate di, int iAdvance)
		{
			return this.DaysInMonth(ref di);
		}

		// Token: 0x06015284 RID: 86660 RVA: 0x00824E6A File Offset: 0x0082306A
		public virtual bool IsYearLeap(int year)
		{
			return SakaCalendarImpl.IsYearLeap(year);
		}

		// Token: 0x06015285 RID: 86661 RVA: 0x00824E72 File Offset: 0x00823072
		public virtual bool IsYearLeap(int year, int era)
		{
			return this.IsYearLeap(year);
		}

		// Token: 0x06015286 RID: 86662 RVA: 0x00824E7B File Offset: 0x0082307B
		public virtual int MonthsInYear(ref SimpleDate di)
		{
			if (!this.IsSupportedYear(di.Year))
			{
				throw new ArgumentOutOfRangeException();
			}
			return SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x06015287 RID: 86663 RVA: 0x00824E96 File Offset: 0x00823096
		public int GetEraOffset(int era)
		{
			return 0;
		}

		// Token: 0x06015288 RID: 86664 RVA: 0x00824E99 File Offset: 0x00823099
		public virtual int GetEraJulianDay(int era)
		{
			return 1;
		}

		// Token: 0x0400DC0C RID: 56332
		private SakaCalendarImpl _myImpl;
	}
}
