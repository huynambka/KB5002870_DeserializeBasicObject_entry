using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.TaskLinkCreationInformation", ValueObject = true, ServerTypeId = "{735b458f-32e6-4629-a7a5-ecc8451e2fe1}")]
public class TaskLinkCreationInformation : ClientValueObject
{
	private DependencyType m_dependencyType;

	private Guid m_endId;

	private Guid m_id;

	private string m_linkLagDuration;

	private Guid m_startId;

	[Remote]
	public DependencyType DependencyType
	{
		get
		{
			return m_dependencyType;
		}
		set
		{
			m_dependencyType = value;
		}
	}

	[Remote]
	public Guid EndId
	{
		get
		{
			return m_endId;
		}
		set
		{
			m_endId = value;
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
	public string LinkLagDuration
	{
		get
		{
			return m_linkLagDuration;
		}
		set
		{
			m_linkLagDuration = value;
		}
	}

	[Remote]
	public Guid StartId
	{
		get
		{
			return m_startId;
		}
		set
		{
			m_startId = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{735b458f-32e6-4629-a7a5-ecc8451e2fe1}";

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
		writer.WriteAttributeString("Name", "DependencyType");
		DataConvert.WriteValueToXmlElement(writer, (object)DependencyType, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "EndId");
		DataConvert.WriteValueToXmlElement(writer, (object)EndId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LinkLagDuration");
		DataConvert.WriteValueToXmlElement(writer, (object)LinkLagDuration, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "StartId");
		DataConvert.WriteValueToXmlElement(writer, (object)StartId, serializationContext);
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
		case "DependencyType":
			flag = true;
			reader.ReadName();
			m_dependencyType = reader.ReadEnum<DependencyType>();
			break;
		case "EndId":
			flag = true;
			reader.ReadName();
			m_endId = reader.ReadGuid();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "LinkLagDuration":
			flag = true;
			reader.ReadName();
			m_linkLagDuration = reader.ReadString();
			break;
		case "StartId":
			flag = true;
			reader.ReadName();
			m_startId = reader.ReadGuid();
			break;
		}
		return flag;
	}
}
