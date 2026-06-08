using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[GeneratedCode("wsdl", "2.0.50727.42")]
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
