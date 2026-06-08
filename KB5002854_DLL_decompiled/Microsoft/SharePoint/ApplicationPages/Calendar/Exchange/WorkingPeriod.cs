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
public class WorkingPeriod
{
	private string dayOfWeekField;

	private int startTimeInMinutesField;

	private int endTimeInMinutesField;

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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
