using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.LookupTableCreationInformation", ValueObject = true, ServerTypeId = "{65b9287a-3a7e-4477-a18b-f116bf2716f1}")]
public class LookupTableCreationInformation : ClientValueObject
{
	private IEnumerable<LookupEntryCreationInformation> m_entries;

	private Guid m_id;

	private IEnumerable<LookupMask> m_masks;

	private string m_name;

	private LookupTableSortOrder m_sortOrder;

	[Remote]
	public IEnumerable<LookupEntryCreationInformation> Entries
	{
		get
		{
			return m_entries;
		}
		set
		{
			m_entries = value;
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
	public IEnumerable<LookupMask> Masks
	{
		get
		{
			return m_masks;
		}
		set
		{
			m_masks = value;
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
	public LookupTableSortOrder SortOrder
	{
		get
		{
			return m_sortOrder;
		}
		set
		{
			m_sortOrder = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{65b9287a-3a7e-4477-a18b-f116bf2716f1}";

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
		writer.WriteAttributeString("Name", "Entries");
		DataConvert.WriteValueToXmlElement(writer, (object)Entries, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Masks");
		DataConvert.WriteValueToXmlElement(writer, (object)Masks, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Name");
		DataConvert.WriteValueToXmlElement(writer, (object)Name, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SortOrder");
		DataConvert.WriteValueToXmlElement(writer, (object)SortOrder, serializationContext);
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
		case "Entries":
			flag = true;
			reader.ReadName();
			m_entries = reader.ReadList<LookupEntryCreationInformation>();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "Masks":
			flag = true;
			reader.ReadName();
			m_masks = reader.ReadList<LookupMask>();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			m_name = reader.ReadString();
			break;
		case "SortOrder":
			flag = true;
			reader.ReadName();
			m_sortOrder = reader.ReadEnum<LookupTableSortOrder>();
			break;
		}
		return flag;
	}
}
