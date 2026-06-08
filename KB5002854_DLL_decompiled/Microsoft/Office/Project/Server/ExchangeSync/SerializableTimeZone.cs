using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class SerializableTimeZone
{
	private int biasField;

	private SerializableTimeZoneTime standardTimeField;

	private SerializableTimeZoneTime daylightTimeField;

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
