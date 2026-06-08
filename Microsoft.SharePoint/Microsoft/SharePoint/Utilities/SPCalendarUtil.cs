using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021A5 RID: 8613
	internal class SPCalendarUtil
	{
		// Token: 0x060152CA RID: 86730 RVA: 0x008257E1 File Offset: 0x008239E1
		internal static bool IsYearInRange(int year, int yearL, int yearH)
		{
			return year >= yearL && year <= yearH;
		}

		// Token: 0x060152CB RID: 86731 RVA: 0x008257F0 File Offset: 0x008239F0
		internal static bool IsYearMonthInRange(int year, int month, int yearL, int monthL, int yearH, int monthH)
		{
			return (year > yearL || (year == yearL && month >= monthL)) && (year < yearH || (year == yearH && month <= monthH));
		}

		// Token: 0x060152CC RID: 86732 RVA: 0x00825816 File Offset: 0x00823A16
		internal static bool IsDateInRange(int year, int month, int day, int yearL, int monthL, int dayL, int yearH, int monthH, int dayH)
		{
			return (year > yearL || (year == yearL && (month > monthL || (month == monthL && day >= dayL)))) && (year < yearH || (year == yearH && (month < monthH || (month == monthH && day <= dayH))));
		}
	}
}
