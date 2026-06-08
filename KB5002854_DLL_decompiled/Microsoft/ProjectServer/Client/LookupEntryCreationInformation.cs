using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.LookupEntryCreationInformation", ValueObject = true, ServerTypeId = "{94b03b0e-e73f-42f2-907e-bfa010beb957}")]
public class LookupEntryCreationInformation : ClientValueObject
{
	private string m_description;

	private Guid m_id;

	private Guid m_parentId;

	private decimal m_sortIndex;

	private LookupEntryValue m_value;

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
	public decimal SortIndex
	{
		get
		{
			return m_sortIndex;
		}
		set
		{
			m_sortIndex = value;
		}
	}

	[Remote]
	public LookupEntryValue Value
	{
		get
		{
			return m_value;
		}
		set
		{
			m_value = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{94b03b0e-e73f-42f2-907e-bfa010beb957}";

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
		writer.WriteAttributeString("Name", "Description");
		DataConvert.WriteValueToXmlElement(writer, (object)Description, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ParentId");
		DataConvert.WriteValueToXmlElement(writer, (object)ParentId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SortIndex");
		DataConvert.WriteValueToXmlElement(writer, (object)SortIndex, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Value");
		DataConvert.WriteValueToXmlElement(writer, (object)Value, serializationContext);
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
		case "Description":
			flag = true;
			reader.ReadName();
			m_description = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "ParentId":
			flag = true;
			reader.ReadName();
			m_parentId = reader.ReadGuid();
			break;
		case "SortIndex":
			flag = true;
			reader.ReadName();
			m_sortIndex = reader.ReadDecimal();
			break;
		case "Value":
			flag = true;
			reader.ReadName();
			m_value = reader.Read<LookupEntryValue>();
			break;
		}
		return flag;
	}
}
