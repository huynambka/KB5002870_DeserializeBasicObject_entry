using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class TaskRecurrenceType
{
	private RecurrencePatternBaseType itemField;

	private RecurrenceRangeBaseType item1Field;

	[XmlElement("AbsoluteMonthlyRecurrence", typeof(AbsoluteMonthlyRecurrencePatternType), Order = 0)]
	[XmlElement("AbsoluteYearlyRecurrence", typeof(AbsoluteYearlyRecurrencePatternType), Order = 0)]
	[XmlElement("DailyRecurrence", typeof(DailyRecurrencePatternType), Order = 0)]
	[XmlElement("DailyRegeneration", typeof(DailyRegeneratingPatternType), Order = 0)]
	[XmlElement("MonthlyRegeneration", typeof(MonthlyRegeneratingPatternType), Order = 0)]
	[XmlElement("RelativeMonthlyRecurrence", typeof(RelativeMonthlyRecurrencePatternType), Order = 0)]
	[XmlElement("RelativeYearlyRecurrence", typeof(RelativeYearlyRecurrencePatternType), Order = 0)]
	[XmlElement("WeeklyRecurrence", typeof(WeeklyRecurrencePatternType), Order = 0)]
	[XmlElement("WeeklyRegeneration", typeof(WeeklyRegeneratingPatternType), Order = 0)]
	[XmlElement("YearlyRegeneration", typeof(YearlyRegeneratingPatternType), Order = 0)]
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

	[XmlElement("EndDateRecurrence", typeof(EndDateRecurrenceRangeType), Order = 1)]
	[XmlElement("NoEndRecurrence", typeof(NoEndRecurrenceRangeType), Order = 1)]
	[XmlElement("NumberedRecurrence", typeof(NumberedRecurrenceRangeType), Order = 1)]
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
