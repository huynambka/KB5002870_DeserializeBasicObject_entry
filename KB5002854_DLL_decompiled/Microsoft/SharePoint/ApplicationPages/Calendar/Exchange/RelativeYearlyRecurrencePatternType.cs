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
public class RelativeYearlyRecurrencePatternType : RecurrencePatternBaseType
{
	private string daysOfWeekField;

	private DayOfWeekIndexType dayOfWeekIndexField;

	private MonthNamesType monthField;

	[XmlElement(Order = 0)]
	public string DaysOfWeek
	{
		get
		{
			return daysOfWeekField;
		}
		set
		{
			daysOfWeekField = value;
		}
	}

	[XmlElement(Order = 1)]
	public DayOfWeekIndexType DayOfWeekIndex
	{
		get
		{
			return dayOfWeekIndexField;
		}
		set
		{
			dayOfWeekIndexField = value;
		}
	}

	[XmlElement(Order = 2)]
	public MonthNamesType Month
	{
		get
		{
			return monthField;
		}
		set
		{
			monthField = value;
		}
	}
}
