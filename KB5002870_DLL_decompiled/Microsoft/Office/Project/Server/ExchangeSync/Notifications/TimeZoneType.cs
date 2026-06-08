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
public class TimeZoneType
{
	private string baseOffsetField;

	private TimeChangeType standardField;

	private TimeChangeType daylightField;

	private string timeZoneNameField;

	[XmlElement(DataType = "duration")]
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
