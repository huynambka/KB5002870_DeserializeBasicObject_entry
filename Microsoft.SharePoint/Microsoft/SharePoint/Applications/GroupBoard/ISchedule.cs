using System;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034D4 RID: 13524
	internal interface ISchedule
	{
		// Token: 0x0601F89D RID: 129181
		string[] ExpandGroupId(string[] ids);

		// Token: 0x0601F89E RID: 129182
		string HolidayName(SimpleDate date);

		// Token: 0x0601F89F RID: 129183
		string AllHolidays(SimpleDate date, string stDelimiter);

		// Token: 0x0601F8A0 RID: 129184
		string AllHolidaysWithCategory(SimpleDate date, string stDelimiter);

		// Token: 0x0601F8A1 RID: 129185
		bool IsHoliday(SimpleDate date);

		// Token: 0x0601F8A2 RID: 129186
		bool IsHoliday(DateTime date);

		// Token: 0x0601F8A3 RID: 129187
		DateTime NormalizeDate(SimpleDate sDate);

		// Token: 0x0601F8A4 RID: 129188
		bool IsSunday(SimpleDate date);

		// Token: 0x0601F8A5 RID: 129189
		bool IsSaturday(SimpleDate date);

		// Token: 0x0601F8A6 RID: 129190
		void DataBind(SPCalendarItemContainer container, bool time24);
	}
}
