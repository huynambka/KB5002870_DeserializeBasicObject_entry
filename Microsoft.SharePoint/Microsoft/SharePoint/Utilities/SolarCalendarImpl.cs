using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002195 RID: 8597
	internal class SolarCalendarImpl
	{
		// Token: 0x0601520F RID: 86543 RVA: 0x00823E62 File Offset: 0x00822062
		internal static bool IsYearLeap(int year)
		{
			return year % 400 == 0 || (year % 100 != 0 && year % 4 == 0);
		}

		// Token: 0x06015210 RID: 86544 RVA: 0x00823E7F File Offset: 0x0082207F
		internal static int MonthsInYear()
		{
			return (int)SolarCalendarImpl._MonthsInYear;
		}

		// Token: 0x0400DBFB RID: 56315
		protected static short _MonthsInYear = 12;

		// Token: 0x0400DBFC RID: 56316
		protected static int _DaysIn400Years = 146097;
	}
}
