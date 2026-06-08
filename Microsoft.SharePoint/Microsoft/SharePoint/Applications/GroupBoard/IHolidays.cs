using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034CF RID: 13519
	internal interface IHolidays
	{
		// Token: 0x0601F87E RID: 129150
		string HolidayName(DateTime dt);

		// Token: 0x0601F87F RID: 129151
		string AllHolidays(DateTime dt, string stDelimiter);

		// Token: 0x0601F880 RID: 129152
		string AllHolidaysWithCategory(DateTime dt, string stDelimiter);

		// Token: 0x0601F881 RID: 129153
		bool IsHoliday(DateTime dt);
	}
}
