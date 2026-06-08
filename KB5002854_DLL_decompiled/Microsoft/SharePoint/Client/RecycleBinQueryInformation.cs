using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RecycleBinQueryInformation", ValueObject = true, ServerTypeId = "{d525b376-6849-48db-b9d3-7a58f1b00bdf}")]
public class RecycleBinQueryInformation : ClientValueObject
{
	private bool m_isAscending;

	private RecycleBinItemState m_itemState;

	private RecycleBinOrderBy m_orderBy;

	private string m_pagingInfo;

	private int m_rowLimit;

	private bool m_showOnlyMyItems;

	[Remote]
	public bool IsAscending
	{
		get
		{
			return m_isAscending;
		}
		set
		{
			m_isAscending = value;
		}
	}

	[Remote]
	public RecycleBinItemState ItemState
	{
		get
		{
			return m_itemState;
		}
		set
		{
			m_itemState = value;
		}
	}

	[Remote]
	public RecycleBinOrderBy OrderBy
	{
		get
		{
			return m_orderBy;
		}
		set
		{
			m_orderBy = value;
		}
	}

	[Remote]
	public string PagingInfo
	{
		get
		{
			return m_pagingInfo;
		}
		set
		{
			m_pagingInfo = value;
		}
	}

	[Remote]
	public int RowLimit
	{
		get
		{
			return m_rowLimit;
		}
		set
		{
			m_rowLimit = value;
		}
	}

	[Remote]
	public bool ShowOnlyMyItems
	{
		get
		{
			return m_showOnlyMyItems;
		}
		set
		{
			m_showOnlyMyItems = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{d525b376-6849-48db-b9d3-7a58f1b00bdf}";

	public RecycleBinQueryInformation()
	{
		m_pagingInfo = null;
		m_orderBy = RecycleBinOrderBy.Min;
		m_rowLimit = 50;
		m_itemState = RecycleBinItemState.FirstStageRecycleBin;
		m_isAscending = true;
		m_showOnlyMyItems = true;
	}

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
		writer.WriteAttributeString("Name", "IsAscending");
		DataConvert.WriteValueToXmlElement(writer, (object)IsAscending, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ItemState");
		DataConvert.WriteValueToXmlElement(writer, (object)ItemState, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "OrderBy");
		DataConvert.WriteValueToXmlElement(writer, (object)OrderBy, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "PagingInfo");
		DataConvert.WriteValueToXmlElement(writer, (object)PagingInfo, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RowLimit");
		DataConvert.WriteValueToXmlElement(writer, (object)RowLimit, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ShowOnlyMyItems");
		DataConvert.WriteValueToXmlElement(writer, (object)ShowOnlyMyItems, serializationContext);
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
		case "IsAscending":
			flag = true;
			reader.ReadName();
			m_isAscending = reader.ReadBoolean();
			break;
		case "ItemState":
			flag = true;
			reader.ReadName();
			m_itemState = reader.ReadEnum<RecycleBinItemState>();
			break;
		case "OrderBy":
			flag = true;
			reader.ReadName();
			m_orderBy = reader.ReadEnum<RecycleBinOrderBy>();
			break;
		case "PagingInfo":
			flag = true;
			reader.ReadName();
			m_pagingInfo = reader.ReadString();
			break;
		case "RowLimit":
			flag = true;
			reader.ReadName();
			m_rowLimit = reader.ReadInt32();
			break;
		case "ShowOnlyMyItems":
			flag = true;
			reader.ReadName();
			m_showOnlyMyItems = reader.ReadBoolean();
			break;
		}
		return flag;
	}
}
