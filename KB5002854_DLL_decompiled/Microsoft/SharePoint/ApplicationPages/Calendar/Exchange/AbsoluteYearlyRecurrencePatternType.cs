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
public class AbsoluteYearlyRecurrencePatternType : RecurrencePatternBaseType
{
	private int dayOfMonthField;

	private MonthNamesType monthField;

	[XmlElement(Order = 0)]
	public int DayOfMonth
	{
		get
		{
			return dayOfMonthField;
		}
		set
		{
			dayOfMonthField = value;
		}
	}

	[XmlElement(Order = 1)]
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
