using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002199 RID: 8601
	internal class SPGregorianCalendar : ISPCalendar
	{
		// Token: 0x0601524B RID: 86603 RVA: 0x008244D1 File Offset: 0x008226D1
		public virtual bool IsSupportedYear(int year)
		{
			return SPCalendarUtil.IsYearInRange(year, 1601, 8900);
		}

		// Token: 0x0601524C RID: 86604 RVA: 0x008244E3 File Offset: 0x008226E3
		public virtual bool IsSupportedMonth(int year, int month)
		{
			return SPCalendarUtil.IsYearMonthInRange(year, month, 1601, 1, 8900, 12) && month >= 1 && month <= SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x0601524D RID: 86605 RVA: 0x0082450C File Offset: 0x0082270C
		public virtual bool IsSupportedDate(ref SimpleDate di)
		{
			return SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 1601, 1, 1, 8900, 12, 31) && di.Month >= 1 && di.Month <= SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x0601524E RID: 86606 RVA: 0x00824560 File Offset: 0x00822760
		public virtual bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			return this.IsSupportedDate(ref di) && di.Day > 0 && (di.Day < 29 || di.Day <= GregorianCalendarImpl.DaysInMonth(di.Year + this.GetEraOffset(di.Era), di.Month));
		}

		// Token: 0x0601524F RID: 86607 RVA: 0x008245B6 File Offset: 0x008227B6
		public virtual bool IsSupportedJulianDay(int JDay)
		{
			return JDay >= 0 && JDay <= 2666269;
		}

		// Token: 0x06015250 RID: 86608 RVA: 0x008245C9 File Offset: 0x008227C9
		public virtual int DateToJulianDay(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			if (!this.IsSupportedDate(ref di))
			{
				throw new ArgumentOutOfRangeException();
			}
			return GregorianCalendarImpl.DateToJulianDay(di.Year + this.GetEraOffset(di.Era), di.Month, di.Day);
		}

		// Token: 0x06015251 RID: 86609 RVA: 0x008245FE File Offset: 0x008227FE
		public virtual void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			if (!this.IsSupportedJulianDay(jDay))
			{
				throw new ArgumentOutOfRangeException();
			}
			GregorianCalendarImpl.JulianDayToDate(jDay, ref di);
			di.Year -= this.GetEraOffset(di.Era);
			di.Era = 1;
		}

		// Token: 0x06015252 RID: 86610 RVA: 0x00824636 File Offset: 0x00822836
		public virtual bool IsYearLeap(int year)
		{
			return this.IsYearLeap(year, 1);
		}

		// Token: 0x06015253 RID: 86611 RVA: 0x00824640 File Offset: 0x00822840
		public virtual bool IsYearLeap(int year, int era)
		{
			if (!this.IsSupportedYear(year))
			{
				throw new ArgumentOutOfRangeException();
			}
			return SolarCalendarImpl.IsYearLeap(year + this.GetEraOffset(era));
		}

		// Token: 0x06015254 RID: 86612 RVA: 0x0082465F File Offset: 0x0082285F
		public virtual int MonthsInYear(ref SimpleDate di)
		{
			if (!this.IsSupportedYear(di.Year))
			{
				throw new ArgumentOutOfRangeException();
			}
			return SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x06015255 RID: 86613 RVA: 0x0082467A File Offset: 0x0082287A
		public virtual int DaysInMonth(ref SimpleDate di)
		{
			if (!this.IsSupportedMonth(di.Year, di.Month))
			{
				throw new ArgumentOutOfRangeException();
			}
			return GregorianCalendarImpl.DaysInMonth(di.Year + this.GetEraOffset(di.Era), di.Month);
		}

		// Token: 0x06015256 RID: 86614 RVA: 0x008246B4 File Offset: 0x008228B4
		public virtual int DaysInMonth(ref SimpleDate di, int iAdvance)
		{
			return this.DaysInMonth(ref di);
		}

		// Token: 0x06015257 RID: 86615 RVA: 0x008246BD File Offset: 0x008228BD
		public virtual int GetEraOffset(int era)
		{
			return 0;
		}

		// Token: 0x06015258 RID: 86616 RVA: 0x008246C0 File Offset: 0x008228C0
		public virtual int GetEraJulianDay(int era)
		{
			return 1;
		}
	}
}
