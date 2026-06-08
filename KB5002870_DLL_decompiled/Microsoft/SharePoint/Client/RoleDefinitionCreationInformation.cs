using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RoleDefinitionCreationInformation", ValueObject = true, ServerTypeId = "{59eddf82-1018-4677-8067-69e16efd3495}")]
public class RoleDefinitionCreationInformation : ClientValueObject
{
	private BasePermissions m_basePermissions;

	private string m_description;

	private string m_name;

	private int m_order;

	[Remote]
	public BasePermissions BasePermissions
	{
		get
		{
			return m_basePermissions;
		}
		set
		{
			m_basePermissions = value;
		}
	}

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
	public int Order
	{
		get
		{
			return m_order;
		}
		set
		{
			m_order = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{59eddf82-1018-4677-8067-69e16efd3495}";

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
		writer.WriteAttributeString("Name", "BasePermissions");
		DataConvert.WriteValueToXmlElement(writer, (object)BasePermissions, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Description");
		DataConvert.WriteValueToXmlElement(writer, (object)Description, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Name");
		DataConvert.WriteValueToXmlElement(writer, (object)Name, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Order");
		DataConvert.WriteValueToXmlElement(writer, (object)Order, serializationContext);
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
		case "BasePermissions":
			flag = true;
			reader.ReadName();
			m_basePermissions = reader.Read<BasePermissions>();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			m_description = reader.ReadString();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			m_name = reader.ReadString();
			break;
		case "Order":
			flag = true;
			reader.ReadName();
			m_order = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
