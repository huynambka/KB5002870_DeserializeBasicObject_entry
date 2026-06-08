using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E2E RID: 3630
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum ExceptionPropertyURIType
	{
		// Token: 0x040057AC RID: 22444
		[XmlEnum("attachment:Name")]
		attachmentName,
		// Token: 0x040057AD RID: 22445
		[XmlEnum("attachment:ContentType")]
		attachmentContentType,
		// Token: 0x040057AE RID: 22446
		[XmlEnum("attachment:Content")]
		attachmentContent,
		// Token: 0x040057AF RID: 22447
		[XmlEnum("recurrence:Month")]
		recurrenceMonth,
		// Token: 0x040057B0 RID: 22448
		[XmlEnum("recurrence:DayOfWeekIndex")]
		recurrenceDayOfWeekIndex,
		// Token: 0x040057B1 RID: 22449
		[XmlEnum("recurrence:DaysOfWeek")]
		recurrenceDaysOfWeek,
		// Token: 0x040057B2 RID: 22450
		[XmlEnum("recurrence:DayOfMonth")]
		recurrenceDayOfMonth,
		// Token: 0x040057B3 RID: 22451
		[XmlEnum("recurrence:Interval")]
		recurrenceInterval,
		// Token: 0x040057B4 RID: 22452
		[XmlEnum("recurrence:NumberOfOccurrences")]
		recurrenceNumberOfOccurrences,
		// Token: 0x040057B5 RID: 22453
		[XmlEnum("timezone:Offset")]
		timezoneOffset
	}
}
