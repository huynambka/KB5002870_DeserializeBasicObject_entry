using System;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC;

public class SerializedField : IField
{
	private string name;

	private int lcid;

	private Guid propertySet;

	private object serializableValue;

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

	[XmlAttribute("L")]
	public int FieldLcid
	{
		get
		{
			return lcid;
		}
		set
		{
			lcid = value;
		}
	}

	[XmlAttribute("P")]
	public Guid FieldPropertySet
	{
		get
		{
			return propertySet;
		}
		set
		{
			propertySet = value;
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
	[XmlElement("OB", typeof(object))]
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
			return serializableValue;
		}
		set
		{
			serializableValue = value;
		}
	}

	[XmlIgnore]
	public int? LCID => lcid;

	[XmlIgnore]
	public Guid? PropertySet
	{
		get
		{
			if (propertySet == Guid.Empty)
			{
				return null;
			}
			return propertySet;
		}
	}

	public SerializedField()
	{
	}

	internal SerializedField(IField field)
	{
		Util.EnsureNotNull("field", field);
		name = field.Name;
		serializableValue = field.Value;
		lcid = (field.LCID.HasValue ? field.LCID.Value : 0);
		propertySet = (field.PropertySet.HasValue ? field.PropertySet.Value : Guid.Empty);
	}
}
