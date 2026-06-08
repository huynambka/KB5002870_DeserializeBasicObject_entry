using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D36 RID: 3382
	internal abstract class SummaryTableRenderer : AjaxCalendarTableRenderer
	{
		// Token: 0x06009071 RID: 36977 RVA: 0x003E96C8 File Offset: 0x003E78C8
		internal SummaryTableRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
			: base(dateOpt, alternateCal)
		{
		}

		// Token: 0x06009072 RID: 36978 RVA: 0x003E96D4 File Offset: 0x003E78D4
		protected string GetDayStyle(DayOfWeek dow)
		{
			switch (dow)
			{
			case DayOfWeek.Sunday:
				return "ms-acal-day0";
			case DayOfWeek.Monday:
				return "ms-acal-day1";
			case DayOfWeek.Tuesday:
				return "ms-acal-day2";
			case DayOfWeek.Wednesday:
				return "ms-acal-day3";
			case DayOfWeek.Thursday:
				return "ms-acal-day4";
			case DayOfWeek.Friday:
				return "ms-acal-day5";
			}
			return "ms-acal-day6";
		}

		// Token: 0x040050F3 RID: 20723
		protected const string c_cssSummaryItemRow = "ms-acal-summary-itemrow";

		// Token: 0x040050F4 RID: 20724
		protected const string c_cssSummaryDayRow = "ms-acal-summary-dayrow";

		// Token: 0x040050F5 RID: 20725
		protected const string c_cssDay0 = "ms-acal-day0";

		// Token: 0x040050F6 RID: 20726
		protected const string c_cssDay1 = "ms-acal-day1";

		// Token: 0x040050F7 RID: 20727
		protected const string c_cssDay2 = "ms-acal-day2";

		// Token: 0x040050F8 RID: 20728
		protected const string c_cssDay3 = "ms-acal-day3";

		// Token: 0x040050F9 RID: 20729
		protected const string c_cssDay4 = "ms-acal-day4";

		// Token: 0x040050FA RID: 20730
		protected const string c_cssDay5 = "ms-acal-day5";

		// Token: 0x040050FB RID: 20731
		protected const string c_cssDay6 = "ms-acal-day6";
	}
}
