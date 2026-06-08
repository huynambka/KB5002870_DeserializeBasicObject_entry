using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.StatusAssignmentCreationInformation", ValueObject = true, ServerTypeId = "{2b7abc77-4aea-4a63-9eec-ef34a21c8ba1}")]
public class StatusAssignmentCreationInformation : ClientValueObject
{
	private string m_comment;

	private Guid m_id;

	private Guid m_projectId;

	private StatusTaskCreationInformation m_task;

	[Remote]
	public string Comment
	{
		get
		{
			return m_comment;
		}
		set
		{
			m_comment = value;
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
	public Guid ProjectId
	{
		get
		{
			return m_projectId;
		}
		set
		{
			m_projectId = value;
		}
	}

	[Remote]
	public StatusTaskCreationInformation Task
	{
		get
		{
			return m_task;
		}
		set
		{
			m_task = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{2b7abc77-4aea-4a63-9eec-ef34a21c8ba1}";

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
		writer.WriteAttributeString("Name", "Comment");
		DataConvert.WriteValueToXmlElement(writer, (object)Comment, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ProjectId");
		DataConvert.WriteValueToXmlElement(writer, (object)ProjectId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Task");
		DataConvert.WriteValueToXmlElement(writer, (object)Task, serializationContext);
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
		case "Comment":
			flag = true;
			reader.ReadName();
			m_comment = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "ProjectId":
			flag = true;
			reader.ReadName();
			m_projectId = reader.ReadGuid();
			break;
		case "Task":
			flag = true;
			reader.ReadName();
			m_task = reader.Read<StatusTaskCreationInformation>();
			break;
		}
		return flag;
	}
}
