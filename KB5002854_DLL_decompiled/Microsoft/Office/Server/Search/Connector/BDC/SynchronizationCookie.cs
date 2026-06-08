using System;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC;

public class SynchronizationCookie
{
	private string name;

	private object cookieValue;

	[XmlAttribute("N")]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	[XmlElement("B", typeof(bool))]
	[XmlElement("BY", typeof(byte))]
	[XmlElement("C", typeof(char))]
	[XmlElement("D", typeof(decimal))]
	[XmlElement("DB", typeof(double))]
	[XmlElement("DT", typeof(DateTime))]
	[XmlElement("G", typeof(Guid))]
	[XmlElement("I16", typeof(short))]
	[XmlElement("I32", typeof(int))]
	[XmlElement("I64", typeof(long))]
	[XmlElement("S", typeof(string))]
	[XmlElement("SB", typeof(sbyte))]
	[XmlElement("SG", typeof(float))]
	[XmlElement("TS", typeof(TimeSpan))]
	[XmlElement("UI16", typeof(ushort))]
	[XmlElement("UI32", typeof(uint))]
	[XmlElement("UI64", typeof(ulong))]
	public object Value
	{
		get
		{
			return cookieValue;
		}
		set
		{
			cookieValue = value;
		}
	}

	public SynchronizationCookie()
	{
	}

	internal SynchronizationCookie(string name, object value)
	{
		Name = name;
		Value = value;
	}
}
