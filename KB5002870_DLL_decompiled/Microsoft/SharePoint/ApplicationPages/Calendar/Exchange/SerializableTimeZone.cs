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
public class SerializableTimeZone
{
	private int biasField;

	private SerializableTimeZoneTime standardTimeField;

	private SerializableTimeZoneTime daylightTimeField;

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
	public SerializableTimeZoneTime StandardTime
	{
		get
		{
			return standardTimeField;
		}
		set
		{
			standardTimeField = value;
		}
	}

	[XmlElement(Order = 2)]
	public SerializableTimeZoneTime DaylightTime
	{
		get
		{
			return daylightTimeField;
		}
		set
		{
			daylightTimeField = value;
		}
	}
}
