using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.TimeZoneInformation", ValueObject = true, ServerTypeId = "{09e18222-7e4d-488b-811d-6ef43f31d17f}")]
public sealed class TimeZoneInformation : ClientValueObject
{
	private int m_bias;

	private int m_daylightBias;

	private int m_standardBias;

	[Remote]
	public int Bias => m_bias;

	[Remote]
	public int DaylightBias => m_daylightBias;

	[Remote]
	public int StandardBias => m_standardBias;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{09e18222-7e4d-488b-811d-6ef43f31d17f}";

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override void WriteToXml(XmlWriter writer, SerializationContext serializationContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (serializationContext == null)
		{
			throw new ArgumentNullException("serializationContext");
		}
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Bias");
		DataConvert.WriteValueToXmlElement(writer, (object)Bias, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "DaylightBias");
		DataConvert.WriteValueToXmlElement(writer, (object)DaylightBias, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "StandardBias");
		DataConvert.WriteValueToXmlElement(writer, (object)StandardBias, serializationContext);
		writer.WriteEndElement();
		((ClientValueObject)this).WriteToXml(writer, serializationContext);
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientValueObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "Bias":
			flag = true;
			reader.ReadName();
			m_bias = reader.ReadInt32();
			break;
		case "DaylightBias":
			flag = true;
			reader.ReadName();
			m_daylightBias = reader.ReadInt32();
			break;
		case "StandardBias":
			flag = true;
			reader.ReadName();
			m_standardBias = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
