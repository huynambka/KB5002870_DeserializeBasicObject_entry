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
[XmlInclude(typeof(AbsoluteMonthlyRecurrencePatternType))]
[XmlInclude(typeof(DailyRecurrencePatternType))]
[XmlInclude(typeof(DailyRegeneratingPatternType))]
[XmlInclude(typeof(MonthlyRegeneratingPatternType))]
[XmlInclude(typeof(RegeneratingPatternBaseType))]
[XmlInclude(typeof(RelativeMonthlyRecurrencePatternType))]
[XmlInclude(typeof(WeeklyRecurrencePatternType))]
[XmlInclude(typeof(WeeklyRegeneratingPatternType))]
[XmlInclude(typeof(YearlyRegeneratingPatternType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class IntervalRecurrencePatternBaseType : RecurrencePatternBaseType
{
	private int intervalField;

	[XmlElement(Order = 0)]
	public int Interval
	{
		get
		{
			return intervalField;
		}
		set
		{
			intervalField = value;
		}
	}
}
