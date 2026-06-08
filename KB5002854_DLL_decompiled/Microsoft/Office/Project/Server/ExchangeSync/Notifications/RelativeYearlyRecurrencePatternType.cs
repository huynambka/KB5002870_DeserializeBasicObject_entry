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
public class RelativeYearlyRecurrencePatternType : RecurrencePatternBaseType
{
	private string daysOfWeekField;

	private DayOfWeekIndexType dayOfWeekIndexField;

	private MonthNamesType monthField;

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
