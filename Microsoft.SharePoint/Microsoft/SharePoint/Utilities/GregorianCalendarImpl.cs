using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002196 RID: 8598
	internal class GregorianCalendarImpl : SolarCalendarImpl
	{
		// Token: 0x06015213 RID: 86547 RVA: 0x00823EA1 File Offset: 0x008220A1
		private GregorianCalendarImpl()
		{
		}

		// Token: 0x06015214 RID: 86548 RVA: 0x00823EA9 File Offset: 0x008220A9
		internal static int DateToJulianDay(int year, int month, int day)
		{
			return GregorianCalendarImpl.YearToJulianDay(year) + (int)GregorianCalendarImpl._DaysAccumInMonths[SolarCalendarImpl.IsYearLeap(year) ? 1 : 0, month - 1] + day - 1;
		}

		// Token: 0x06015215 RID: 86549 RVA: 0x00823ED0 File Offset: 0x008220D0
		internal static int YearToJulianDay(int year)
		{
			int num = year - 1601;
			return 365 * num + num / 4 - num / 100 + num / 400;
		}

		// Token: 0x06015216 RID: 86550 RVA: 0x00823F00 File Offset: 0x00822100
		internal static void JulianDayToDate(int jDay, ref SimpleDate di)
		{
			di.Year = 1601 + (jDay * 400 + 600) / SolarCalendarImpl._DaysIn400Years;
			jDay -= GregorianCalendarImpl.YearToJulianDay(di.Year);
			bool flag;
			if (jDay < 0)
			{
				di.Year--;
				flag = SolarCalendarImpl.IsYearLeap(di.Year);
				jDay += (flag ? 366 : 365);
			}
			else
			{
				flag = SolarCalendarImpl.IsYearLeap(di.Year);
			}
			di.Month = 1 + (jDay >> 5);
			if (di.Month < (int)SolarCalendarImpl._MonthsInYear && jDay >= (int)GregorianCalendarImpl._DaysAccumInMonths[flag ? 1 : 0, di.Month])
			{
				di.Month++;
			}
			di.Day = 1 + jDay - (int)GregorianCalendarImpl._DaysAccumInMonths[flag ? 1 : 0, di.Month - 1];
		}

		// Token: 0x06015217 RID: 86551 RVA: 0x00823FE0 File Offset: 0x008221E0
		internal static int DaysInMonth(int year, int month)
		{
			bool flag = SolarCalendarImpl.IsYearLeap(year);
			return (int)(GregorianCalendarImpl._DaysAccumInMonths[flag ? 1 : 0, month] - GregorianCalendarImpl._DaysAccumInMonths[flag ? 1 : 0, month - 1]);
		}

		// Token: 0x0400DBFD RID: 56317
		protected static short[,] _DaysAccumInMonths = new short[,]
		{
			{
				0, 31, 59, 90, 120, 151, 181, 212, 243, 273,
				304, 334, 365
			},
			{
				0, 31, 60, 91, 121, 152, 182, 213, 244, 274,
				305, 335, 366
			}
		};
	}
}
