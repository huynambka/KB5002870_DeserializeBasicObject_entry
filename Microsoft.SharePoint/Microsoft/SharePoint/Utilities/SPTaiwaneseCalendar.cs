using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200219C RID: 8604
	internal class SPTaiwaneseCalendar : SPGregorianCalendar
	{
		// Token: 0x0601526C RID: 86636 RVA: 0x00824AF0 File Offset: 0x00822CF0
		public override bool IsSupportedYear(int year)
		{
			return SPCalendarUtil.IsYearInRange(year, 1, 2088);
		}

		// Token: 0x0601526D RID: 86637 RVA: 0x00824AFE File Offset: 0x00822CFE
		public override bool IsSupportedMonth(int year, int month)
		{
			return SPCalendarUtil.IsYearMonthInRange(year, month, 1, 1, 2088, 12) && month >= 1 && month <= SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x0601526E RID: 86638 RVA: 0x00824B24 File Offset: 0x00822D24
		public override bool IsSupportedDate(ref SimpleDate di)
		{
			return SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 1, 1, 1, 2088, 12, 31) && di.Month >= 1 && di.Month <= SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x0601526F RID: 86639 RVA: 0x00824B74 File Offset: 0x00822D74
		public override bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			return this.IsSupportedDate(ref di) && di.Day > 0 && (di.Day < 29 || di.Day <= GregorianCalendarImpl.DaysInMonth(di.Year + this.GetEraOffset(di.Era), di.Month));
		}

		// Token: 0x06015270 RID: 86640 RVA: 0x00824BCA File Offset: 0x00822DCA
		public override bool IsSupportedJulianDay(int JDay)
		{
			return JDay >= 113589 && JDay <= 876215;
		}

		// Token: 0x06015271 RID: 86641 RVA: 0x00824BE1 File Offset: 0x00822DE1
		public override int GetEraOffset(int era)
		{
			return 1911;
		}
	}
}
