using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class WorkingPeriod
{
	private string dayOfWeekField;

	private int startTimeInMinutesField;

	private int endTimeInMinutesField;

	public string DayOfWeek
	{
		get
		{
			return dayOfWeekField;
		}
		set
		{
			dayOfWeekField = value;
		}
	}

	public int StartTimeInMinutes
	{
		get
		{
			return startTimeInMinutesField;
		}
		set
		{
			startTimeInMinutesField = value;
		}
	}

	public int EndTimeInMinutes
	{
		get
		{
			return endTimeInMinutesField;
		}
		set
		{
			endTimeInMinutesField = value;
		}
	}
}
