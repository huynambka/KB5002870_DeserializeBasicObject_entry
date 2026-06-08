using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ContentTypeCreationInformation", ValueObject = true, ServerTypeId = "{168f3091-4554-4f14-8866-b20d48e45b54}")]
public class ContentTypeCreationInformation : ClientValueObject
{
	private string m_description;

	private string m_group;

	private string m_id;

	private string m_name;

	private ContentType m_parentContentType;

	[Remote]
	public string Description
	{
		get
		{
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	[Remote]
	public string Group
	{
		get
		{
			return m_group;
		}
		set
		{
			m_group = value;
		}
	}

	[Remote]
	public string Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	[Remote]
	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	[Remote]
	public ContentType ParentContentType
	{
		get
		{
			return m_parentContentType;
		}
		set
		{
			m_parentContentType = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{168f3091-4554-4f14-8866-b20d48e45b54}";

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
		writer.WriteAttributeString("Name", "Description");
		DataConvert.WriteValueToXmlElement(writer, (object)Description, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Group");
		DataConvert.WriteValueToXmlElement(writer, (object)Group, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Name");
		DataConvert.WriteValueToXmlElement(writer, (object)Name, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ParentContentType");
		DataConvert.WriteValueToXmlElement(writer, (object)ParentContentType, serializationContext);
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
		case "Description":
			flag = true;
			reader.ReadName();
			m_description = reader.ReadString();
			break;
		case "Group":
			flag = true;
			reader.ReadName();
			m_group = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadString();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			m_name = reader.ReadString();
			break;
		}
		return flag;
	}
}
