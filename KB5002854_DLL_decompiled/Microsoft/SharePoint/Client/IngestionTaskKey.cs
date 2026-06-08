using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.IngestionTaskKey", ValueObject = true, ServerTypeId = "{3314041b-e208-4492-a0e9-a275fa3f6204}")]
public class IngestionTaskKey : ClientValueObject
{
	private string m_ingestionTableAccountKey;

	private string m_ingestionTableAccountName;

	private string m_jobId;

	private string m_taskId;

	private string m_tenantName;

	[Remote]
	public string IngestionTableAccountKey
	{
		get
		{
			return m_ingestionTableAccountKey;
		}
		set
		{
			m_ingestionTableAccountKey = value;
		}
	}

	[Remote]
	public string IngestionTableAccountName
	{
		get
		{
			return m_ingestionTableAccountName;
		}
		set
		{
			m_ingestionTableAccountName = value;
		}
	}

	[Remote]
	public string JobId
	{
		get
		{
			return m_jobId;
		}
		set
		{
			m_jobId = value;
		}
	}

	[Remote]
	public string TaskId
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

	[Remote]
	public string TenantName
	{
		get
		{
			return m_tenantName;
		}
		set
		{
			m_tenantName = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{3314041b-e208-4492-a0e9-a275fa3f6204}";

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
		writer.WriteAttributeString("Name", "IngestionTableAccountKey");
		DataConvert.WriteValueToXmlElement(writer, (object)IngestionTableAccountKey, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IngestionTableAccountName");
		DataConvert.WriteValueToXmlElement(writer, (object)IngestionTableAccountName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "JobId");
		DataConvert.WriteValueToXmlElement(writer, (object)JobId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "TaskId");
		DataConvert.WriteValueToXmlElement(writer, (object)TaskId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "TenantName");
		DataConvert.WriteValueToXmlElement(writer, (object)TenantName, serializationContext);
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
		case "IngestionTableAccountKey":
			flag = true;
			reader.ReadName();
			m_ingestionTableAccountKey = reader.ReadString();
			break;
		case "IngestionTableAccountName":
			flag = true;
			reader.ReadName();
			m_ingestionTableAccountName = reader.ReadString();
			break;
		case "JobId":
			flag = true;
			reader.ReadName();
			m_jobId = reader.ReadString();
			break;
		case "TaskId":
			flag = true;
			reader.ReadName();
			m_taskId = reader.ReadString();
			break;
		case "TenantName":
			flag = true;
			reader.ReadName();
			m_tenantName = reader.ReadString();
			break;
		}
		return flag;
	}
}
