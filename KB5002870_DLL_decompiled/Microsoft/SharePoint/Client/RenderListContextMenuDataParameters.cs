using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RenderListContextMenuDataParameters", ValueObject = true, ServerTypeId = "{775a72c4-6d8f-457f-ad76-d2779ca29921}")]
public class RenderListContextMenuDataParameters : ClientValueObject
{
	private string m_cascDelWarnMessage;

	private string m_customAction;

	private string m_field;

	private string m_iD;

	private string m_inplaceFullListSearch;

	private string m_inplaceSearchQuery;

	private string m_isCSR;

	private string m_isXslView;

	private string m_itemId;

	private string m_listViewPageUrl;

	private string m_overrideScope;

	private string m_rootFolder;

	private string m_view;

	private string m_viewCount;

	[Remote]
	public string CascDelWarnMessage
	{
		get
		{
			return m_cascDelWarnMessage;
		}
		set
		{
			m_cascDelWarnMessage = value;
		}
	}

	[Remote]
	public string CustomAction
	{
		get
		{
			return m_customAction;
		}
		set
		{
			m_customAction = value;
		}
	}

	[Remote]
	public string Field
	{
		get
		{
			return m_field;
		}
		set
		{
			m_field = value;
		}
	}

	[Remote]
	public string ID
	{
		get
		{
			return m_iD;
		}
		set
		{
			m_iD = value;
		}
	}

	[Remote]
	public string InplaceFullListSearch
	{
		get
		{
			return m_inplaceFullListSearch;
		}
		set
		{
			m_inplaceFullListSearch = value;
		}
	}

	[Remote]
	public string InplaceSearchQuery
	{
		get
		{
			return m_inplaceSearchQuery;
		}
		set
		{
			m_inplaceSearchQuery = value;
		}
	}

	[Remote]
	public string IsCSR
	{
		get
		{
			return m_isCSR;
		}
		set
		{
			m_isCSR = value;
		}
	}

	[Remote]
	public string IsXslView
	{
		get
		{
			return m_isXslView;
		}
		set
		{
			m_isXslView = value;
		}
	}

	[Remote]
	public string ItemId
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
	public string ListViewPageUrl
	{
		get
		{
			return m_listViewPageUrl;
		}
		set
		{
			m_listViewPageUrl = value;
		}
	}

	[Remote]
	public string OverrideScope
	{
		get
		{
			return m_overrideScope;
		}
		set
		{
			m_overrideScope = value;
		}
	}

	[Remote]
	public string RootFolder
	{
		get
		{
			return m_rootFolder;
		}
		set
		{
			m_rootFolder = value;
		}
	}

	[Remote]
	public string View
	{
		get
		{
			return m_view;
		}
		set
		{
			m_view = value;
		}
	}

	[Remote]
	public string ViewCount
	{
		get
		{
			return m_viewCount;
		}
		set
		{
			m_viewCount = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{775a72c4-6d8f-457f-ad76-d2779ca29921}";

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
		writer.WriteAttributeString("Name", "CascDelWarnMessage");
		DataConvert.WriteValueToXmlElement(writer, (object)CascDelWarnMessage, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "CustomAction");
		DataConvert.WriteValueToXmlElement(writer, (object)CustomAction, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Field");
		DataConvert.WriteValueToXmlElement(writer, (object)Field, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ID");
		DataConvert.WriteValueToXmlElement(writer, (object)ID, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "InplaceFullListSearch");
		DataConvert.WriteValueToXmlElement(writer, (object)InplaceFullListSearch, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "InplaceSearchQuery");
		DataConvert.WriteValueToXmlElement(writer, (object)InplaceSearchQuery, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsCSR");
		DataConvert.WriteValueToXmlElement(writer, (object)IsCSR, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsXslView");
		DataConvert.WriteValueToXmlElement(writer, (object)IsXslView, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ItemId");
		DataConvert.WriteValueToXmlElement(writer, (object)ItemId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ListViewPageUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)ListViewPageUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "OverrideScope");
		DataConvert.WriteValueToXmlElement(writer, (object)OverrideScope, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RootFolder");
		DataConvert.WriteValueToXmlElement(writer, (object)RootFolder, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "View");
		DataConvert.WriteValueToXmlElement(writer, (object)View, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ViewCount");
		DataConvert.WriteValueToXmlElement(writer, (object)ViewCount, serializationContext);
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
		case "CascDelWarnMessage":
			flag = true;
			reader.ReadName();
			m_cascDelWarnMessage = reader.ReadString();
			break;
		case "CustomAction":
			flag = true;
			reader.ReadName();
			m_customAction = reader.ReadString();
			break;
		case "Field":
			flag = true;
			reader.ReadName();
			m_field = reader.ReadString();
			break;
		case "ID":
			flag = true;
			reader.ReadName();
			m_iD = reader.ReadString();
			break;
		case "InplaceFullListSearch":
			flag = true;
			reader.ReadName();
			m_inplaceFullListSearch = reader.ReadString();
			break;
		case "InplaceSearchQuery":
			flag = true;
			reader.ReadName();
			m_inplaceSearchQuery = reader.ReadString();
			break;
		case "IsCSR":
			flag = true;
			reader.ReadName();
			m_isCSR = reader.ReadString();
			break;
		case "IsXslView":
			flag = true;
			reader.ReadName();
			m_isXslView = reader.ReadString();
			break;
		case "ItemId":
			flag = true;
			reader.ReadName();
			m_itemId = reader.ReadString();
			break;
		case "ListViewPageUrl":
			flag = true;
			reader.ReadName();
			m_listViewPageUrl = reader.ReadString();
			break;
		case "OverrideScope":
			flag = true;
			reader.ReadName();
			m_overrideScope = reader.ReadString();
			break;
		case "RootFolder":
			flag = true;
			reader.ReadName();
			m_rootFolder = reader.ReadString();
			break;
		case "View":
			flag = true;
			reader.ReadName();
			m_view = reader.ReadString();
			break;
		case "ViewCount":
			flag = true;
			reader.ReadName();
			m_viewCount = reader.ReadString();
			break;
		}
		return flag;
	}
}
