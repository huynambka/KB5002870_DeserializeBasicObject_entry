using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021A1 RID: 8609
	internal abstract class SPFarEastLunarCalendar
	{
		// Token: 0x060152AA RID: 86698 RVA: 0x00825333 File Offset: 0x00823533
		protected SPFarEastLunarCalendar(FarEastLunarCalendarImpl impl)
		{
			this._myImpl = impl;
		}

		// Token: 0x060152AB RID: 86699 RVA: 0x00825342 File Offset: 0x00823542
		public virtual bool IsSupportedYear(int year)
		{
			return SPCalendarUtil.IsYearInRange(year, 1960, 2049);
		}

		// Token: 0x060152AC RID: 86700 RVA: 0x00825354 File Offset: 0x00823554
		public virtual bool IsSupportedMonth(int year, int month)
		{
			return SPCalendarUtil.IsYearMonthInRange(year, month, 1960, 1, 2049, 12) && month >= 1 && month <= this._myImpl.MonthsInYear(year);
		}

		// Token: 0x060152AD RID: 86701 RVA: 0x00825384 File Offset: 0x00823584
		public virtual bool IsSupportedDate(ref SimpleDate di)
		{
			return SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 1960, 1, 1, 2049, 12, 7) && di.Month >= 1 && di.Month <= this._myImpl.MonthsInYear(di.Year);
		}

		// Token: 0x060152AE RID: 86702 RVA: 0x008253E0 File Offset: 0x008235E0
		public virtual bool IsSupportedJulianDay(int JDay)
		{
			return JDay >= 131148 && JDay <= 163994;
		}

		// Token: 0x060152AF RID: 86703 RVA: 0x008253F7 File Offset: 0x008235F7
		public virtual bool IsYearLeap(int year)
		{
			return this._myImpl.MonthsInYear(year) == 13;
		}

		// Token: 0x060152B0 RID: 86704 RVA: 0x00825409 File Offset: 0x00823609
		public virtual bool IsYearLeap(int year, int era)
		{
			return this.IsYearLeap(year);
		}

		// Token: 0x060152B1 RID: 86705 RVA: 0x00825412 File Offset: 0x00823612
		public int GetEraOffset(int era)
		{
			return 0;
		}

		// Token: 0x060152B2 RID: 86706 RVA: 0x00825415 File Offset: 0x00823615
		public virtual int GetEraJulianDay(int era)
		{
			return 1;
		}

		// Token: 0x060152B3 RID: 86707 RVA: 0x00825418 File Offset: 0x00823618
		public virtual int DateToJulianDay(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			if (!this.IsSupportedDate(ref di))
			{
				throw new ArgumentOutOfRangeException("di");
			}
			return this._myImpl.DateToJulianDay(di.Year, di.Month, di.Day, new MonthIn90ToDaysFunc(this._myImpl.MonthIn90ToDays));
		}

		// Token: 0x060152B4 RID: 86708 RVA: 0x00825467 File Offset: 0x00823667
		public virtual void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			if (!this.IsSupportedJulianDay(jDay))
			{
				throw new ArgumentOutOfRangeException("jDay");
			}
			this._myImpl.JulianDayToDate(jDay, ref di, new MonthIn90ToDaysFunc(this._myImpl.MonthIn90ToDays));
		}

		// Token: 0x060152B5 RID: 86709 RVA: 0x0082549B File Offset: 0x0082369B
		public virtual int MonthsInYear(ref SimpleDate di)
		{
			if (!this.IsSupportedYear(di.Year))
			{
				throw new ArgumentOutOfRangeException("di");
			}
			return this._myImpl.MonthsInYear(di.Year);
		}

		// Token: 0x060152B6 RID: 86710 RVA: 0x008254C8 File Offset: 0x008236C8
		public virtual int DaysInMonth(ref SimpleDate di)
		{
			if (!this.IsSupportedMonth(di.Year, di.Month))
			{
				throw new ArgumentOutOfRangeException("di");
			}
			return this._myImpl.DaysInMonth(di.Year, di.Month, new MonthIn90ToDaysFunc(this._myImpl.MonthIn90ToDays));
		}

		// Token: 0x060152B7 RID: 86711 RVA: 0x0082551C File Offset: 0x0082371C
		public virtual int DaysInMonth(ref SimpleDate di, int iAdvance)
		{
			return this.DaysInMonth(ref di);
		}

		// Token: 0x060152B8 RID: 86712 RVA: 0x00825525 File Offset: 0x00823725
		public virtual bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			return this.IsSupportedDate(ref di) && di.Day > 0 && (di.Day < 29 || di.Day <= this.DaysInMonth(ref di));
		}

		// Token: 0x0400DC11 RID: 56337
		private FarEastLunarCalendarImpl _myImpl;
	}
}
