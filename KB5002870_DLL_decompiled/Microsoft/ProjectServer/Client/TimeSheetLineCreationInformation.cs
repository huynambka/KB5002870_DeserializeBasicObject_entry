using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.TimeSheetLineCreationInformation", ValueObject = true, ServerTypeId = "{dbbd87af-f81d-413f-9899-957de504618a}")]
public class TimeSheetLineCreationInformation : ClientValueObject
{
	private Guid m_assignmentId;

	private string m_comment;

	private Guid m_id;

	private TimeSheetLineClass m_lineClass;

	private Guid m_projectId;

	private string m_taskName;

	[Remote]
	public Guid AssignmentId
	{
		get
		{
			return m_assignmentId;
		}
		set
		{
			m_assignmentId = value;
		}
	}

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
	public TimeSheetLineClass LineClass
	{
		get
		{
			return m_lineClass;
		}
		set
		{
			m_lineClass = value;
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
	public string TaskName
	{
		get
		{
			return m_taskName;
		}
		set
		{
			m_taskName = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{dbbd87af-f81d-413f-9899-957de504618a}";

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
		writer.WriteAttributeString("Name", "AssignmentId");
		DataConvert.WriteValueToXmlElement(writer, (object)AssignmentId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Comment");
		DataConvert.WriteValueToXmlElement(writer, (object)Comment, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LineClass");
		DataConvert.WriteValueToXmlElement(writer, (object)LineClass, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ProjectId");
		DataConvert.WriteValueToXmlElement(writer, (object)ProjectId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "TaskName");
		DataConvert.WriteValueToXmlElement(writer, (object)TaskName, serializationContext);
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
		case "AssignmentId":
			flag = true;
			reader.ReadName();
			m_assignmentId = reader.ReadGuid();
			break;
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
		case "LineClass":
			flag = true;
			reader.ReadName();
			m_lineClass = reader.ReadEnum<TimeSheetLineClass>();
			break;
		case "ProjectId":
			flag = true;
			reader.ReadName();
			m_projectId = reader.ReadGuid();
			break;
		case "TaskName":
			flag = true;
			reader.ReadName();
			m_taskName = reader.ReadString();
			break;
		}
		return flag;
	}
}
