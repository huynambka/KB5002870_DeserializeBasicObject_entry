using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client.Workflow;

[ScriptType("SP.Workflow.WorkflowAssociationCreationInformation", ValueObject = true, ServerTypeId = "{3c812f4f-8465-41cb-b298-bd33b2604a51}")]
public class WorkflowAssociationCreationInformation : ClientValueObject
{
	private string m_contentTypeAssociationHistoryListName;

	private string m_contentTypeAssociationTaskListName;

	private List m_historyList;

	private string m_name;

	private List m_taskList;

	private WorkflowTemplate m_template;

	[Remote]
	public string ContentTypeAssociationHistoryListName
	{
		get
		{
			return m_contentTypeAssociationHistoryListName;
		}
		set
		{
			m_contentTypeAssociationHistoryListName = value;
		}
	}

	[Remote]
	public string ContentTypeAssociationTaskListName
	{
		get
		{
			return m_contentTypeAssociationTaskListName;
		}
		set
		{
			m_contentTypeAssociationTaskListName = value;
		}
	}

	[Remote]
	public List HistoryList
	{
		get
		{
			return m_historyList;
		}
		set
		{
			m_historyList = value;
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
	public List TaskList
	{
		get
		{
			return m_taskList;
		}
		set
		{
			m_taskList = value;
		}
	}

	[Remote]
	public WorkflowTemplate Template
	{
		get
		{
			return m_template;
		}
		set
		{
			m_template = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{3c812f4f-8465-41cb-b298-bd33b2604a51}";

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
		writer.WriteAttributeString("Name", "ContentTypeAssociationHistoryListName");
		DataConvert.WriteValueToXmlElement(writer, (object)ContentTypeAssociationHistoryListName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ContentTypeAssociationTaskListName");
		DataConvert.WriteValueToXmlElement(writer, (object)ContentTypeAssociationTaskListName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "HistoryList");
		DataConvert.WriteValueToXmlElement(writer, (object)HistoryList, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Name");
		DataConvert.WriteValueToXmlElement(writer, (object)Name, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "TaskList");
		DataConvert.WriteValueToXmlElement(writer, (object)TaskList, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Template");
		DataConvert.WriteValueToXmlElement(writer, (object)Template, serializationContext);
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
		case "ContentTypeAssociationHistoryListName":
			flag = true;
			reader.ReadName();
			m_contentTypeAssociationHistoryListName = reader.ReadString();
			break;
		case "ContentTypeAssociationTaskListName":
			flag = true;
			reader.ReadName();
			m_contentTypeAssociationTaskListName = reader.ReadString();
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
