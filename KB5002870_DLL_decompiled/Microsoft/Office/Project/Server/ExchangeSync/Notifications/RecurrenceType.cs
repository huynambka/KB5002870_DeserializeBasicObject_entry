using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class RecurrenceType
{
	private RecurrencePatternBaseType itemField;

	private RecurrenceRangeBaseType item1Field;

	[XmlElement("AbsoluteMonthlyRecurrence", typeof(AbsoluteMonthlyRecurrencePatternType))]
	[XmlElement("AbsoluteYearlyRecurrence", typeof(AbsoluteYearlyRecurrencePatternType))]
	[XmlElement("DailyRecurrence", typeof(DailyRecurrencePatternType))]
	[XmlElement("RelativeMonthlyRecurrence", typeof(RelativeMonthlyRecurrencePatternType))]
	[XmlElement("RelativeYearlyRecurrence", typeof(RelativeYearlyRecurrencePatternType))]
	[XmlElement("WeeklyRecurrence", typeof(WeeklyRecurrencePatternType))]
	public RecurrencePatternBaseType Item
	{
		get
		{
			return itemField;
		}
		set
		{
			itemField = value;
		}
	}

	[XmlElement("EndDateRecurrence", typeof(EndDateRecurrenceRangeType))]
	[XmlElement("NoEndRecurrence", typeof(NoEndRecurrenceRangeType))]
	[XmlElement("NumberedRecurrence", typeof(NumberedRecurrenceRangeType))]
	public RecurrenceRangeBaseType Item1
	{
		get
		{
			return item1Field;
		}
		set
		{
			item1Field = value;
		}
	}
}
