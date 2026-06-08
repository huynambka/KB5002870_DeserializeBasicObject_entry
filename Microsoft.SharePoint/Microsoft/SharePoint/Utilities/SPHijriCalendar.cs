using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200219F RID: 8607
	internal class SPHijriCalendar : ISPCalendar
	{
		// Token: 0x06015289 RID: 86665 RVA: 0x00824E9C File Offset: 0x0082309C
		public SPHijriCalendar()
		{
			this._myImpl = new HijriCalendarImpl();
		}

		// Token: 0x0601528A RID: 86666 RVA: 0x00824EAF File Offset: 0x008230AF
		public virtual bool IsSupportedYear(int year)
		{
			return SPCalendarUtil.IsYearInRange(year, 1009, 3482);
		}

		// Token: 0x0601528B RID: 86667 RVA: 0x00824EC1 File Offset: 0x008230C1
		public virtual bool IsSupportedMonth(int year, int month)
		{
			return SPCalendarUtil.IsYearMonthInRange(year, month, 1009, 7, 3482, 1) && month >= 1 && month <= this._myImpl.MonthsInYear();
		}

		// Token: 0x0601528C RID: 86668 RVA: 0x00824EEF File Offset: 0x008230EF
		public virtual bool IsSupportedDate(ref SimpleDate di)
		{
			return this.IsSupportedDate(ref di, 0, 0);
		}

		// Token: 0x0601528D RID: 86669 RVA: 0x00824EFC File Offset: 0x008230FC
		public virtual bool IsSupportedDate(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			return SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 1009, 7, 1, 3482, 1, 30) && di.Month >= 1 && di.Month <= this._myImpl.MonthsInYear();
		}

		// Token: 0x0601528E RID: 86670 RVA: 0x00824F52 File Offset: 0x00823152
		public virtual bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			return this.IsSupportedDate(ref di, iAdvance, jDayCurrent) && di.Day > 0 && (di.Day < 29 || di.Day <= this.DaysInMonth(ref di, iAdvance, jDayCurrent));
		}

		// Token: 0x0601528F RID: 86671 RVA: 0x00824F8A File Offset: 0x0082318A
		public static bool IsSupportedAdvance(int iAdvance)
		{
			return iAdvance >= -3 && iAdvance <= 3;
		}

		// Token: 0x06015290 RID: 86672 RVA: 0x00824F9A File Offset: 0x0082319A
		public virtual bool IsSupportedJulianDay(int jDay)
		{
			return jDay >= 4 && jDay <= 876204;
		}

		// Token: 0x06015291 RID: 86673 RVA: 0x00824FB0 File Offset: 0x008231B0
		public virtual int DateToJulianDay(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			if (!this.IsSupportedDate(ref di, iAdvance, jDayCurrent))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (!SPHijriCalendar.IsSupportedAdvance(iAdvance))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (iAdvance != 0 && jDayCurrent != 0 && !this.IsSupportedJulianDay(jDayCurrent))
			{
				throw new ArgumentOutOfRangeException();
			}
			int num = this._myImpl.DefaultToday(jDayCurrent);
			return this._myImpl.DateToJulianDay(di.Year, di.Month, di.Day, iAdvance, num);
		}

		// Token: 0x06015292 RID: 86674 RVA: 0x00825020 File Offset: 0x00823220
		public virtual void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			if (!this.IsSupportedJulianDay(jDay))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (!SPHijriCalendar.IsSupportedAdvance(iAdvance))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (iAdvance != 0 && jDayCurrent != 0 && !this.IsSupportedJulianDay(jDayCurrent))
			{
				throw new ArgumentOutOfRangeException();
			}
			jDayCurrent = this._myImpl.DefaultToday(jDayCurrent);
			this._myImpl.JulianDayToDate(jDay, ref di, iAdvance, jDayCurrent);
		}

		// Token: 0x06015293 RID: 86675 RVA: 0x00825080 File Offset: 0x00823280
		public virtual int DaysInMonth(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			if (!this.IsSupportedMonth(di.Year, di.Month))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (!SPHijriCalendar.IsSupportedAdvance(iAdvance))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (iAdvance != 0 && jDayCurrent != 0 && !this.IsSupportedJulianDay(jDayCurrent))
			{
				throw new ArgumentOutOfRangeException();
			}
			int num = this._myImpl.DefaultToday(jDayCurrent);
			return this._myImpl.DaysInMonth(di.Year, di.Month, iAdvance, num);
		}

		// Token: 0x06015294 RID: 86676 RVA: 0x008250F0 File Offset: 0x008232F0
		public virtual int DaysInMonth(ref SimpleDate di, int iAdvance)
		{
			int num = 0;
			return this.DaysInMonth(ref di, iAdvance, num);
		}

		// Token: 0x06015295 RID: 86677 RVA: 0x00825108 File Offset: 0x00823308
		public virtual int DaysInMonth(ref SimpleDate di)
		{
			int num = 0;
			return this.DaysInMonth(ref di, num);
		}

		// Token: 0x06015296 RID: 86678 RVA: 0x0082511F File Offset: 0x0082331F
		public virtual int MonthsInYear(ref SimpleDate di)
		{
			if (!this.IsSupportedYear(di.Year))
			{
				throw new ArgumentOutOfRangeException();
			}
			return this._myImpl.MonthsInYear();
		}

		// Token: 0x06015297 RID: 86679 RVA: 0x00825140 File Offset: 0x00823340
		public virtual bool IsYearLeap(int year)
		{
			return this._myImpl.IsYearLeap(year);
		}

		// Token: 0x06015298 RID: 86680 RVA: 0x0082514E File Offset: 0x0082334E
		public virtual bool IsYearLeap(int year, int era)
		{
			return this._myImpl.IsYearLeap(year);
		}

		// Token: 0x06015299 RID: 86681 RVA: 0x0082515C File Offset: 0x0082335C
		public int GetEraOffset(int era)
		{
			return 0;
		}

		// Token: 0x0601529A RID: 86682 RVA: 0x0082515F File Offset: 0x0082335F
		public virtual int GetEraJulianDay(int era)
		{
			return 1;
		}

		// Token: 0x0400DC0D RID: 56333
		private const int MinHijriAdvance = -3;

		// Token: 0x0400DC0E RID: 56334
		private const int MaxHijriAdvance = 3;

		// Token: 0x0400DC0F RID: 56335
		private HijriCalendarImpl _myImpl;
	}
}
