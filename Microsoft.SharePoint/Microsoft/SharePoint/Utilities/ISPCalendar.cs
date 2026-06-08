using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002198 RID: 8600
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISPCalendar
	{
		// Token: 0x0601523D RID: 86589
		bool IsSupportedYear(int year);

		// Token: 0x0601523E RID: 86590
		bool IsSupportedMonth(int year, int month);

		// Token: 0x0601523F RID: 86591
		bool IsSupportedDate(ref SimpleDate di);

		// Token: 0x06015240 RID: 86592
		bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent);

		// Token: 0x06015241 RID: 86593
		int DateToJulianDay(ref SimpleDate di, int iAdvance, int jDayCurrent);

		// Token: 0x06015242 RID: 86594
		void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent);

		// Token: 0x06015243 RID: 86595
		bool IsSupportedJulianDay(int JDay);

		// Token: 0x06015244 RID: 86596
		bool IsYearLeap(int year);

		// Token: 0x06015245 RID: 86597
		bool IsYearLeap(int year, int era);

		// Token: 0x06015246 RID: 86598
		int MonthsInYear(ref SimpleDate di);

		// Token: 0x06015247 RID: 86599
		int DaysInMonth(ref SimpleDate di);

		// Token: 0x06015248 RID: 86600
		int DaysInMonth(ref SimpleDate di, int iAdvance);

		// Token: 0x06015249 RID: 86601
		int GetEraOffset(int era);

		// Token: 0x0601524A RID: 86602
		int GetEraJulianDay(int era);
	}
}
