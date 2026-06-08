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
public class TimeZoneType
{
	private string baseOffsetField;

	private TimeChangeType standardField;

	private TimeChangeType daylightField;

	private string timeZoneNameField;

	[XmlElement(DataType = "duration", Order = 0)]
	public string BaseOffset
	{
		get
		{
			return baseOffsetField;
		}
		set
		{
			baseOffsetField = value;
		}
	}

	[XmlElement(Order = 1)]
	public TimeChangeType Standard
	{
		get
		{
			return standardField;
		}
		set
		{
			standardField = value;
		}
	}

	[XmlElement(Order = 2)]
	public TimeChangeType Daylight
	{
		get
		{
			return daylightField;
		}
		set
		{
			daylightField = value;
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
