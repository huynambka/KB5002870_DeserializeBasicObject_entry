using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Hashtag", ValueObject = true, ServerTypeId = "{cdd68411-bc1e-46f6-acc6-9fb857454976}")]
public class Hashtag : ClientValueObject
{
	private string m_actor;

	private string m_application;

	private string m_label;

	private DateTime m_timestamp;

	[Remote]
	public string Actor
	{
		get
		{
			return m_actor;
		}
		set
		{
			m_actor = value;
		}
	}

	[Remote]
	public string Application
	{
		get
		{
			return m_application;
		}
		set
		{
			m_application = value;
		}
	}

	[Remote]
	public string Label
	{
		get
		{
			return m_label;
		}
		set
		{
			m_label = value;
		}
	}

	[Remote]
	public DateTime Timestamp
	{
		get
		{
			return m_timestamp;
		}
		set
		{
			m_timestamp = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{cdd68411-bc1e-46f6-acc6-9fb857454976}";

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
		writer.WriteAttributeString("Name", "Actor");
		DataConvert.WriteValueToXmlElement(writer, (object)Actor, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Application");
		DataConvert.WriteValueToXmlElement(writer, (object)Application, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Label");
		DataConvert.WriteValueToXmlElement(writer, (object)Label, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Timestamp");
		DataConvert.WriteValueToXmlElement(writer, (object)Timestamp, serializationContext);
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
		case "Actor":
			flag = true;
			reader.ReadName();
			m_actor = reader.ReadString();
			break;
		case "Application":
			flag = true;
			reader.ReadName();
			m_application = reader.ReadString();
			break;
		case "Label":
			flag = true;
			reader.ReadName();
			m_label = reader.ReadString();
			break;
		case "Timestamp":
			flag = true;
			reader.ReadName();
			m_timestamp = reader.ReadDateTime();
			break;
		}
		return flag;
	}
}
