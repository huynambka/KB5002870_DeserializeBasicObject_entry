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
public class SerializableTimeZoneTime
{
	private int biasField;

	private string timeField;

	private short dayOrderField;

	private short monthField;

	private string dayOfWeekField;

	private string yearField;

	[XmlElement(Order = 0)]
	public int Bias
	{
		get
		{
			return biasField;
		}
		set
		{
			biasField = value;
		}
	}

	[XmlElement(Order = 1)]
	public string Time
	{
		get
		{
			return timeField;
		}
		set
		{
			timeField = value;
		}
	}

	[XmlElement(Order = 2)]
	public short DayOrder
	{
		get
		{
			return dayOrderField;
		}
		set
		{
			dayOrderField = value;
		}
	}

	[XmlElement(Order = 3)]
	public short Month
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

	[XmlElement(Order = 4)]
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

	[XmlElement(Order = 5)]
	public string Year
	{
		get
		{
			return yearField;
		}
		set
		{
			yearField = value;
		}
	}
}
