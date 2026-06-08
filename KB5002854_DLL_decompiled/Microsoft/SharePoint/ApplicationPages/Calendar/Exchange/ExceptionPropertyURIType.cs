using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public enum ExceptionPropertyURIType
{
	[XmlEnum("attachment:Name")]
	attachmentName,
	[XmlEnum("attachment:ContentType")]
	attachmentContentType,
	[XmlEnum("attachment:Content")]
	attachmentContent,
	[XmlEnum("recurrence:Month")]
	recurrenceMonth,
	[XmlEnum("recurrence:DayOfWeekIndex")]
	recurrenceDayOfWeekIndex,
	[XmlEnum("recurrence:DaysOfWeek")]
	recurrenceDaysOfWeek,
	[XmlEnum("recurrence:DayOfMonth")]
	recurrenceDayOfMonth,
	[XmlEnum("recurrence:Interval")]
	recurrenceInterval,
	[XmlEnum("recurrence:NumberOfOccurrences")]
	recurrenceNumberOfOccurrences,
	[XmlEnum("timezone:Offset")]
	timezoneOffset
}
