using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RelatedItem", ValueObject = true, ServerTypeId = "{627c69f5-12e8-46bc-9052-bd5e46e155d3}")]
public class RelatedItem : ClientValueObject
{
	private string m_iconUrl;

	private int m_itemId;

	private string m_listId;

	private string m_title;

	private string m_url;

	private string m_webId;

	[Remote]
	public string IconUrl
	{
		get
		{
			return m_iconUrl;
		}
		set
		{
			m_iconUrl = value;
		}
	}

	[Remote]
	public int ItemId
	{
		get
		{
			return m_itemId;
		}
		set
		{
			m_itemId = value;
		}
	}

	[Remote]
	public string ListId
	{
		get
		{
			return m_listId;
		}
		set
		{
			m_listId = value;
		}
	}

	[Remote]
	public string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	[Remote]
	public string Url
	{
		get
		{
			return m_url;
		}
		set
		{
			m_url = value;
		}
	}

	[Remote]
	public string WebId
	{
		get
		{
			return m_webId;
		}
		set
		{
			m_webId = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{627c69f5-12e8-46bc-9052-bd5e46e155d3}";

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
		writer.WriteAttributeString("Name", "IconUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)IconUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ItemId");
		DataConvert.WriteValueToXmlElement(writer, (object)ItemId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ListId");
		DataConvert.WriteValueToXmlElement(writer, (object)ListId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Title");
		DataConvert.WriteValueToXmlElement(writer, (object)Title, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Url");
		DataConvert.WriteValueToXmlElement(writer, (object)Url, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "WebId");
		DataConvert.WriteValueToXmlElement(writer, (object)WebId, serializationContext);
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
		case "IconUrl":
			flag = true;
			reader.ReadName();
			m_iconUrl = reader.ReadString();
			break;
		case "ItemId":
			flag = true;
			reader.ReadName();
			m_itemId = reader.ReadInt32();
			break;
		case "ListId":
			flag = true;
			reader.ReadName();
			m_listId = reader.ReadString();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			m_title = reader.ReadString();
			break;
		case "Url":
			flag = true;
			reader.ReadName();
			m_url = reader.ReadString();
			break;
		case "WebId":
			flag = true;
			reader.ReadName();
			m_webId = reader.ReadString();
			break;
		}
		return flag;
	}
}
