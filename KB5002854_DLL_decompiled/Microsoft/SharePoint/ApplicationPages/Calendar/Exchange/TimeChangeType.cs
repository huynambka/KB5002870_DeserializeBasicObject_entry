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
public class TimeChangeType
{
	private string offsetField;

	private object itemField;

	private DateTime timeField;

	private string timeZoneNameField;

	[XmlElement(DataType = "duration", Order = 0)]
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

	[XmlElement("AbsoluteDate", typeof(DateTime), DataType = "date", Order = 1)]
	[XmlElement("RelativeYearlyRecurrence", typeof(RelativeYearlyRecurrencePatternType), Order = 1)]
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

	[XmlElement(DataType = "time", Order = 2)]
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
