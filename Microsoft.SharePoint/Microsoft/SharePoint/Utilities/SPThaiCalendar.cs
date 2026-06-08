using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200219B RID: 8603
	internal class SPThaiCalendar : SPGregorianCalendar
	{
		// Token: 0x06015265 RID: 86629 RVA: 0x008249E6 File Offset: 0x00822BE6
		public override bool IsSupportedYear(int year)
		{
			return SPCalendarUtil.IsYearInRange(year, 2144, 4542);
		}

		// Token: 0x06015266 RID: 86630 RVA: 0x008249F8 File Offset: 0x00822BF8
		public override bool IsSupportedMonth(int year, int month)
		{
			return SPCalendarUtil.IsYearMonthInRange(year, month, 2144, 1, 4542, 12) && month >= 1 && month <= SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x06015267 RID: 86631 RVA: 0x00824A24 File Offset: 0x00822C24
		public override bool IsSupportedDate(ref SimpleDate di)
		{
			return SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 2144, 1, 1, 4542, 12, 31) && di.Month >= 1 && di.Month <= SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x06015268 RID: 86632 RVA: 0x00824A78 File Offset: 0x00822C78
		public override bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			return this.IsSupportedDate(ref di) && di.Day > 0 && (di.Day < 29 || di.Day <= GregorianCalendarImpl.DaysInMonth(di.Year + this.GetEraOffset(di.Era), di.Month));
		}

		// Token: 0x06015269 RID: 86633 RVA: 0x00824ACE File Offset: 0x00822CCE
		public override bool IsSupportedJulianDay(int JDay)
		{
			return JDay >= 0 && JDay <= 876215;
		}

		// Token: 0x0601526A RID: 86634 RVA: 0x00824AE1 File Offset: 0x00822CE1
		public override int GetEraOffset(int era)
		{
			return -543;
		}
	}
}
