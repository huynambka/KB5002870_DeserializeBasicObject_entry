using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D7B RID: 3451
	internal class DailyRange : CalendarRange
	{
		// Token: 0x060094B1 RID: 38065 RVA: 0x003FC9F0 File Offset: 0x003FABF0
		public DailyRange(DateOptions dateOpt, SimpleDate selectedDate)
			: base(dateOpt, selectedDate)
		{
			this.m_startDate = selectedDate;
			this.m_endDate = selectedDate;
			this.m_jdayStart = SPIntlCal.LocalToJulianDay(dateOpt.CalendarType, ref selectedDate, dateOpt.HijriAdjustment);
			this.m_jdayEnd = this.m_jdayStart;
		}
	}
}
