using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021A4 RID: 8612
	internal class SPUmAlQuraCalendar : ISPCalendar
	{
		// Token: 0x060152BB RID: 86715 RVA: 0x00825573 File Offset: 0x00823773
		internal SPUmAlQuraCalendar()
		{
			this._myImpl = new UmAlQuraCalendarImpl();
		}

		// Token: 0x060152BC RID: 86716 RVA: 0x00825586 File Offset: 0x00823786
		public virtual bool IsSupportedYear(int year)
		{
			return SPCalendarUtil.IsYearInRange(year, 1318, 1450);
		}

		// Token: 0x060152BD RID: 86717 RVA: 0x00825598 File Offset: 0x00823798
		public virtual bool IsSupportedMonth(int year, int month)
		{
			return SPCalendarUtil.IsYearMonthInRange(year, month, 1318, 1, 1451, 1) && month >= 1 && month <= this._myImpl.MonthsInYear();
		}

		// Token: 0x060152BE RID: 86718 RVA: 0x008255C8 File Offset: 0x008237C8
		public virtual bool IsSupportedDate(ref SimpleDate di)
		{
			return SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 1318, 1, 1, 1451, 1, 7) && di.Month >= 1 && di.Month <= this._myImpl.MonthsInYear();
		}

		// Token: 0x060152BF RID: 86719 RVA: 0x0082561D File Offset: 0x0082381D
		public virtual bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			return this.IsSupportedDate(ref di) && di.Day > 0 && (di.Day < 29 || di.Day <= this.DaysInMonth(ref di, iAdvance));
		}

		// Token: 0x060152C0 RID: 86720 RVA: 0x00825654 File Offset: 0x00823854
		public virtual int DateToJulianDay(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			if (!this.IsSupportedDate(ref di))
			{
				throw new ArgumentOutOfRangeException("di");
			}
			if (iAdvance != 0 && jDayCurrent != 0 && !this.IsSupportedJulianDay(jDayCurrent))
			{
				throw new ArgumentOutOfRangeException("jDayCurrent");
			}
			return this._myImpl.DateToJulianDay(di.Year, di.Month, di.Day);
		}

		// Token: 0x060152C1 RID: 86721 RVA: 0x008256AC File Offset: 0x008238AC
		public virtual void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			if (!this.IsSupportedJulianDay(jDay))
			{
				throw new ArgumentOutOfRangeException("jDay");
			}
			if (iAdvance != 0 && jDayCurrent != 0 && !this.IsSupportedJulianDay(jDayCurrent))
			{
				throw new ArgumentOutOfRangeException("jDayCurrent");
			}
			jDayCurrent = this._myImpl.DefaultToday(jDayCurrent);
			this._myImpl.JulianDayToDate(jDay, ref di);
		}

		// Token: 0x060152C2 RID: 86722 RVA: 0x00825705 File Offset: 0x00823905
		public virtual bool IsSupportedJulianDay(int jDay)
		{
			return jDay >= 109326 && jDay <= 156477;
		}

		// Token: 0x060152C3 RID: 86723 RVA: 0x0082571C File Offset: 0x0082391C
		public virtual bool IsYearLeap(int year)
		{
			return 11 * (year + 15) % 30 < 11;
		}

		// Token: 0x060152C4 RID: 86724 RVA: 0x0082572C File Offset: 0x0082392C
		public virtual bool IsYearLeap(int year, int era)
		{
			return this.IsYearLeap(year);
		}

		// Token: 0x060152C5 RID: 86725 RVA: 0x00825738 File Offset: 0x00823938
		public virtual int MonthsInYear(ref SimpleDate di)
		{
			if (!this.IsSupportedYear(di.Year) && this.IsSupportedYear(di.Year - 1))
			{
				return -1;
			}
			if (!this.IsSupportedYear(di.Year))
			{
				throw new ArgumentOutOfRangeException("di");
			}
			return this._myImpl.MonthsInYear();
		}

		// Token: 0x060152C6 RID: 86726 RVA: 0x0082578C File Offset: 0x0082398C
		public virtual int DaysInMonth(ref SimpleDate di)
		{
			int num = 0;
			return this.DaysInMonth(ref di, num);
		}

		// Token: 0x060152C7 RID: 86727 RVA: 0x008257A3 File Offset: 0x008239A3
		public virtual int DaysInMonth(ref SimpleDate di, int iAdvance)
		{
			if (!this.IsSupportedMonth(di.Year, di.Month))
			{
				throw new ArgumentOutOfRangeException("di");
			}
			return this._myImpl.DaysInMonth(di.Year, di.Month);
		}

		// Token: 0x060152C8 RID: 86728 RVA: 0x008257DB File Offset: 0x008239DB
		public int GetEraOffset(int era)
		{
			return 0;
		}

		// Token: 0x060152C9 RID: 86729 RVA: 0x008257DE File Offset: 0x008239DE
		public virtual int GetEraJulianDay(int era)
		{
			return 1;
		}

		// Token: 0x0400DC12 RID: 56338
		private UmAlQuraCalendarImpl _myImpl;
	}
}
