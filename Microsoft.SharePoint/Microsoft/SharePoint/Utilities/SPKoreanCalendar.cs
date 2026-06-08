using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200219D RID: 8605
	internal class SPKoreanCalendar : SPGregorianCalendar
	{
		// Token: 0x06015273 RID: 86643 RVA: 0x00824BF0 File Offset: 0x00822DF0
		public override bool IsSupportedYear(int year)
		{
			return SPCalendarUtil.IsYearInRange(year, 3934, 6332);
		}

		// Token: 0x06015274 RID: 86644 RVA: 0x00824C02 File Offset: 0x00822E02
		public override bool IsSupportedMonth(int year, int month)
		{
			return SPCalendarUtil.IsYearMonthInRange(year, month, 3934, 1, 6332, 12) && month >= 1 && month <= SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x06015275 RID: 86645 RVA: 0x00824C2C File Offset: 0x00822E2C
		public override bool IsSupportedDate(ref SimpleDate di)
		{
			return SPCalendarUtil.IsDateInRange(di.Year, di.Month, di.Day, 3934, 1, 1, 6332, 12, 31) && di.Month >= 1 && di.Month <= SolarCalendarImpl.MonthsInYear();
		}

		// Token: 0x06015276 RID: 86646 RVA: 0x00824C80 File Offset: 0x00822E80
		public override bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent)
		{
			return this.IsSupportedDate(ref di) && di.Day > 0 && (di.Day < 29 || di.Day <= GregorianCalendarImpl.DaysInMonth(di.Year + this.GetEraOffset(di.Era), di.Month));
		}

		// Token: 0x06015277 RID: 86647 RVA: 0x00824CD6 File Offset: 0x00822ED6
		public override bool IsSupportedJulianDay(int JDay)
		{
			return JDay >= 0 && JDay <= 876215;
		}

		// Token: 0x06015278 RID: 86648 RVA: 0x00824CE9 File Offset: 0x00822EE9
		public override int GetEraOffset(int era)
		{
			return -2333;
		}
	}
}
