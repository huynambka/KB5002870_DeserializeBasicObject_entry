using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002140 RID: 8512
	[ClientCallableType(Name = "DateTimeFormat")]
	[SubsetCallableType]
	public enum SPDateFormat
	{
		// Token: 0x0400D91B RID: 55579
		DateTime,
		// Token: 0x0400D91C RID: 55580
		DateOnly,
		// Token: 0x0400D91D RID: 55581
		TimeOnly,
		// Token: 0x0400D91E RID: 55582
		ISO8601,
		// Token: 0x0400D91F RID: 55583
		MonthDayOnly,
		// Token: 0x0400D920 RID: 55584
		MonthYearOnly,
		// Token: 0x0400D921 RID: 55585
		LongDate,
		// Token: 0x0400D922 RID: 55586
		UnknownFormat
	}
}
