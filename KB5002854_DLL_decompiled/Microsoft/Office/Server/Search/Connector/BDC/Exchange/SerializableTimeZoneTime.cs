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
public class SerializableTimeZoneTime
{
	private int biasField;

	private string timeField;

	private short dayOrderField;

	private short monthField;

	private string dayOfWeekField;

	private string yearField;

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
