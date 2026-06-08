using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.AssignmentCreationInformation", ValueObject = true, ServerTypeId = "{f9c5fe6f-1a1b-4134-bc78-c145400f9b58}")]
public class AssignmentCreationInformation : ClientValueObject
{
	private DateTime m_finish;

	private Guid m_id;

	private string m_notes;

	private Guid m_resourceId;

	private DateTime m_start;

	private Guid m_taskId;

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
	public Guid ResourceId
	{
		get
		{
			return m_resourceId;
		}
		set
		{
			m_resourceId = value;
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
	public Guid TaskId
	{
		get
		{
			return m_taskId;
		}
		set
		{
			m_taskId = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{f9c5fe6f-1a1b-4134-bc78-c145400f9b58}";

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
		writer.WriteAttributeString("Name", "Notes");
		DataConvert.WriteValueToXmlElement(writer, (object)Notes, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ResourceId");
		DataConvert.WriteValueToXmlElement(writer, (object)ResourceId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Start");
		DataConvert.WriteValueToXmlElement(writer, (object)Start, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "TaskId");
		DataConvert.WriteValueToXmlElement(writer, (object)TaskId, serializationContext);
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
		case "Notes":
			flag = true;
			reader.ReadName();
			m_notes = reader.ReadString();
			break;
		case "ResourceId":
			flag = true;
			reader.ReadName();
			m_resourceId = reader.ReadGuid();
			break;
		case "Start":
			flag = true;
			reader.ReadName();
			m_start = reader.ReadDateTime();
			break;
		case "TaskId":
			flag = true;
			reader.ReadName();
			m_taskId = reader.ReadGuid();
			break;
		}
		return flag;
	}
}
