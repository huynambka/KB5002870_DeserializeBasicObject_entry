using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EnterpriseResourceCreationInformation", ValueObject = true, ServerTypeId = "{4a670666-e25a-42a5-aaf1-f517d9fdae9a}")]
public class EnterpriseResourceCreationInformation : ClientValueObject
{
	private Guid m_id;

	private bool m_isBudget;

	private bool m_isGeneric;

	private bool m_isInactive;

	private string m_name;

	private EnterpriseResourceType m_resourceType;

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
	public bool IsBudget
	{
		get
		{
			return m_isBudget;
		}
		set
		{
			m_isBudget = value;
		}
	}

	[Remote]
	public bool IsGeneric
	{
		get
		{
			return m_isGeneric;
		}
		set
		{
			m_isGeneric = value;
		}
	}

	[Remote]
	public bool IsInactive
	{
		get
		{
			return m_isInactive;
		}
		set
		{
			m_isInactive = value;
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
	public EnterpriseResourceType ResourceType
	{
		get
		{
			return m_resourceType;
		}
		set
		{
			m_resourceType = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{4a670666-e25a-42a5-aaf1-f517d9fdae9a}";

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
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsBudget");
		DataConvert.WriteValueToXmlElement(writer, (object)IsBudget, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsGeneric");
		DataConvert.WriteValueToXmlElement(writer, (object)IsGeneric, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsInactive");
		DataConvert.WriteValueToXmlElement(writer, (object)IsInactive, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Name");
		DataConvert.WriteValueToXmlElement(writer, (object)Name, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ResourceType");
		DataConvert.WriteValueToXmlElement(writer, (object)ResourceType, serializationContext);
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
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "IsBudget":
			flag = true;
			reader.ReadName();
			m_isBudget = reader.ReadBoolean();
			break;
		case "IsGeneric":
			flag = true;
			reader.ReadName();
			m_isGeneric = reader.ReadBoolean();
			break;
		case "IsInactive":
			flag = true;
			reader.ReadName();
			m_isInactive = reader.ReadBoolean();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			m_name = reader.ReadString();
			break;
		case "ResourceType":
			flag = true;
			reader.ReadName();
			m_resourceType = reader.ReadEnum<EnterpriseResourceType>();
			break;
		}
		return flag;
	}
}
