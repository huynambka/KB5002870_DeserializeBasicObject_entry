using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.LookupEntryValue", ValueObject = true, ServerTypeId = "{25dbc933-6b0b-4efe-8e18-a64de9149266}")]
public class LookupEntryValue : ClientValueObject
{
	private DateTime m_dateValue;

	private string m_durationValue;

	private decimal m_numberValue;

	private string m_textValue;

	[Remote]
	public DateTime DateValue
	{
		get
		{
			return m_dateValue;
		}
		set
		{
			m_dateValue = value;
		}
	}

	[Remote]
	public string DurationValue
	{
		get
		{
			return m_durationValue;
		}
		set
		{
			m_durationValue = value;
		}
	}

	[Remote]
	public decimal NumberValue
	{
		get
		{
			return m_numberValue;
		}
		set
		{
			m_numberValue = value;
		}
	}

	[Remote]
	public string TextValue
	{
		get
		{
			return m_textValue;
		}
		set
		{
			m_textValue = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{25dbc933-6b0b-4efe-8e18-a64de9149266}";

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
		writer.WriteAttributeString("Name", "DateValue");
		DataConvert.WriteValueToXmlElement(writer, (object)DateValue, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "DurationValue");
		DataConvert.WriteValueToXmlElement(writer, (object)DurationValue, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "NumberValue");
		DataConvert.WriteValueToXmlElement(writer, (object)NumberValue, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "TextValue");
		DataConvert.WriteValueToXmlElement(writer, (object)TextValue, serializationContext);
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
		case "DateValue":
			flag = true;
			reader.ReadName();
			m_dateValue = reader.ReadDateTime();
			break;
		case "DurationValue":
			flag = true;
			reader.ReadName();
			m_durationValue = reader.ReadString();
			break;
		case "NumberValue":
			flag = true;
			reader.ReadName();
			m_numberValue = reader.ReadDecimal();
			break;
		case "TextValue":
			flag = true;
			reader.ReadName();
			m_textValue = reader.ReadString();
			break;
		}
		return flag;
	}
}
