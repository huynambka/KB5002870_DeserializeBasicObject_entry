using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldLookupValue", ValueObject = true, ServerTypeId = "{f1d34cc0-9b50-4a78-be78-d5facfcccfb7}")]
public class FieldLookupValue : ClientValueObject
{
	private int m_lookupId;

	private string m_lookupValue;

	[Remote]
	public int LookupId
	{
		get
		{
			return m_lookupId;
		}
		set
		{
			m_lookupId = value;
		}
	}

	[Remote]
	public string LookupValue => m_lookupValue;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{f1d34cc0-9b50-4a78-be78-d5facfcccfb7}";

	internal void SetLookupValue(string value)
	{
		m_lookupValue = value;
	}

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
		writer.WriteAttributeString("Name", "LookupId");
		DataConvert.WriteValueToXmlElement(writer, (object)LookupId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LookupValue");
		DataConvert.WriteValueToXmlElement(writer, (object)LookupValue, serializationContext);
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
		case "LookupId":
			flag = true;
			reader.ReadName();
			m_lookupId = reader.ReadInt32();
			break;
		case "LookupValue":
			flag = true;
			reader.ReadName();
			m_lookupValue = reader.ReadString();
			break;
		}
		return flag;
	}
}
