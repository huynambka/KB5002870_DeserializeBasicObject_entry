using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.TaskCreationInformation", ValueObject = true, ServerTypeId = "{d9571758-4216-4b89-815f-68540fafd74a}")]
public class TaskCreationInformation : ClientValueObject
{
	private Guid m_addAfterId;

	private string m_duration;

	private DateTime m_finish;

	private Guid m_id;

	private bool m_isManual;

	private string m_name;

	private string m_notes;

	private Guid m_parentId;

	private DateTime m_start;

	private User m_statusManager;

	[Remote]
	public Guid AddAfterId
	{
		get
		{
			return m_addAfterId;
		}
		set
		{
			m_addAfterId = value;
		}
	}

	[Remote]
	public string Duration
	{
		get
		{
			return m_duration;
		}
		set
		{
			m_duration = value;
		}
	}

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
	public bool IsManual
	{
		get
		{
			return m_isManual;
		}
		set
		{
			m_isManual = value;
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
	public string Notes
	{
		get
		{
			return m_notes;
		}
		set
		{
			m_notes = value;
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
	public User StatusManager
	{
		get
		{
			return m_statusManager;
		}
		set
		{
			m_statusManager = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{d9571758-4216-4b89-815f-68540fafd74a}";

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
		writer.WriteAttributeString("Name", "AddAfterId");
		DataConvert.WriteValueToXmlElement(writer, (object)AddAfterId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Duration");
		DataConvert.WriteValueToXmlElement(writer, (object)Duration, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Finish");
		DataConvert.WriteValueToXmlElement(writer, (object)Finish, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsManual");
		DataConvert.WriteValueToXmlElement(writer, (object)IsManual, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Name");
		DataConvert.WriteValueToXmlElement(writer, (object)Name, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Notes");
		DataConvert.WriteValueToXmlElement(writer, (object)Notes, serializationContext);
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
		writer.WriteAttributeString("Name", "StatusManager");
		DataConvert.WriteValueToXmlElement(writer, (object)StatusManager, serializationContext);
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
		case "AddAfterId":
			flag = true;
			reader.ReadName();
			m_addAfterId = reader.ReadGuid();
			break;
		case "Duration":
			flag = true;
			reader.ReadName();
			m_duration = reader.ReadString();
			break;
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
		case "IsManual":
			flag = true;
			reader.ReadName();
			m_isManual = reader.ReadBoolean();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			m_name = reader.ReadString();
			break;
		case "Notes":
			flag = true;
			reader.ReadName();
			m_notes = reader.ReadString();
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
		}
		return flag;
	}
}
