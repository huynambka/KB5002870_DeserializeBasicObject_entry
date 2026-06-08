using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.StatusTaskCreationInformation", ValueObject = true, ServerTypeId = "{46b2e157-f944-44fc-84e9-292b0595c1de}")]
public class StatusTaskCreationInformation : ClientValueObject
{
	private DateTime m_finish;

	private Guid m_id;

	private string m_name;

	private Guid m_parentId;

	private DateTime m_start;

	private string m_work;

	[Remote]
	public DateTime Finish
	{
		get
		{
			return m_finish;
		}
		set
		{
			m_finish = value;
		}
	}

	[Remote]
	public Guid Id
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
	public Guid ParentId
	{
		get
		{
			return m_parentId;
		}
		set
		{
			m_parentId = value;
		}
	}

	[Remote]
	public DateTime Start
	{
		get
		{
			return m_start;
		}
		set
		{
			m_start = value;
		}
	}

	[Remote]
	public string Work
	{
		get
		{
			return m_work;
		}
		set
		{
			m_work = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{46b2e157-f944-44fc-84e9-292b0595c1de}";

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
		writer.WriteAttributeString("Name", "Finish");
		DataConvert.WriteValueToXmlElement(writer, (object)Finish, serializationContext);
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
		writer.WriteAttributeString("Name", "ParentId");
		DataConvert.WriteValueToXmlElement(writer, (object)ParentId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Start");
		DataConvert.WriteValueToXmlElement(writer, (object)Start, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Work");
		DataConvert.WriteValueToXmlElement(writer, (object)Work, serializationContext);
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
		case "Finish":
			flag = true;
			reader.ReadName();
			m_finish = reader.ReadDateTime();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			m_name = reader.ReadString();
			break;
		case "ParentId":
			flag = true;
			reader.ReadName();
			m_parentId = reader.ReadGuid();
			break;
		case "Start":
			flag = true;
			reader.ReadName();
			m_start = reader.ReadDateTime();
			break;
		case "Work":
			flag = true;
			reader.ReadName();
			m_work = reader.ReadString();
			break;
		}
		return flag;
	}
}
