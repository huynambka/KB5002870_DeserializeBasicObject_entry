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
public class TimeChangeType
{
	private string offsetField;

	private object itemField;

	private DateTime timeField;

	private string timeZoneNameField;

	[XmlElement(DataType = "duration")]
	public string Offset
	{
		get
		{
			return offsetField;
		}
		set
		{
			offsetField = value;
		}
	}

	[XmlElement("AbsoluteDate", typeof(DateTime), DataType = "date")]
	[XmlElement("RelativeYearlyRecurrence", typeof(RelativeYearlyRecurrencePatternType))]
	public object Item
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

	[XmlElement(DataType = "time")]
	public DateTime Time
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

	[XmlAttribute]
	public string TimeZoneName
	{
		get
		{
			return timeZoneNameField;
		}
		set
		{
			timeZoneNameField = value;
		}
	}
}
