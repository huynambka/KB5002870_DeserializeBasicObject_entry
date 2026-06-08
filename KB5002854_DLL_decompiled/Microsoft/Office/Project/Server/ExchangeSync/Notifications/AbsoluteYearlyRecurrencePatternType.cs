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
public class AbsoluteYearlyRecurrencePatternType : RecurrencePatternBaseType
{
	private int dayOfMonthField;

	private MonthNamesType monthField;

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
