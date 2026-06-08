using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021A6 RID: 8614
	internal class SakaCalendarImpl : SolarCalendarImpl
	{
		// Token: 0x060152CE RID: 86734 RVA: 0x0082585D File Offset: 0x00823A5D
		internal new static bool IsYearLeap(int year)
		{
			return SolarCalendarImpl.IsYearLeap(year + 78);
		}

		// Token: 0x060152CF RID: 86735 RVA: 0x00825868 File Offset: 0x00823A68
		internal int DateToJulianDay(int year, int month, int day)
		{
			return this.YearToJulianDay(year) + (int)this._DaysAccumInMonths[SakaCalendarImpl.IsYearLeap(year) ? 1 : 0, month - 1] + day - 1;
		}

		// Token: 0x060152D0 RID: 86736 RVA: 0x00825890 File Offset: 0x00823A90
		private int YearToJulianDay(int year)
		{
			int num = year - 1123;
			return 365 * num + num / 4 - num / 100 + num / 400 + 80 - SolarCalendarImpl._DaysIn400Years;
		}

		// Token: 0x060152D1 RID: 86737 RVA: 0x008258C8 File Offset: 0x00823AC8
		internal void JulianDayToDate(int jDay, ref SimpleDate di)
		{
			di.Year = 1123 + ((jDay + SolarCalendarImpl._DaysIn400Years - 80) * 400 + 600) / SolarCalendarImpl._DaysIn400Years;
			jDay -= this.YearToJulianDay(di.Year);
			bool flag;
			if (jDay < 0)
			{
				di.Year--;
				flag = SakaCalendarImpl.IsYearLeap(di.Year);
				jDay += (flag ? 366 : 365);
			}
			else
			{
				flag = SakaCalendarImpl.IsYearLeap(di.Year);
			}
			di.Month = 1 + (jDay >> 5);
			if (di.Month < (int)SolarCalendarImpl._MonthsInYear && jDay >= (int)this._DaysAccumInMonths[flag ? 1 : 0, di.Month])
			{
				di.Month++;
			}
			di.Day = 1 + jDay - (int)this._DaysAccumInMonths[flag ? 1 : 0, di.Month - 1];
		}

		// Token: 0x060152D2 RID: 86738 RVA: 0x008259B4 File Offset: 0x00823BB4
		internal int DaysInMonth(int year, int month)
		{
			bool flag = SakaCalendarImpl.IsYearLeap(year);
			return (int)(this._DaysAccumInMonths[flag ? 1 : 0, month] - this._DaysAccumInMonths[flag ? 1 : 0, month - 1]);
		}

		// Token: 0x0400DC13 RID: 56339
		private readonly short[,] _DaysAccumInMonths = new short[,]
		{
			{
				0, 30, 61, 92, 123, 154, 185, 215, 245, 275,
				305, 335, 365
			},
			{
				0, 31, 62, 93, 124, 155, 186, 216, 246, 276,
				306, 336, 366
			}
		};
	}
}
