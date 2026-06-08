using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListItemCollectionPosition", ValueObject = true, ServerTypeId = "{922354eb-c56a-4d88-ad59-67496854efe1}")]
public class ListItemCollectionPosition : ClientValueObject
{
	private string m_pagingInfo;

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

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{922354eb-c56a-4d88-ad59-67496854efe1}";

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
		writer.WriteAttributeString("Name", "PagingInfo");
		DataConvert.WriteValueToXmlElement(writer, (object)PagingInfo, serializationContext);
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
		string text;
		if ((text = peekedName) != null && text == "PagingInfo")
		{
			flag = true;
			reader.ReadName();
			m_pagingInfo = reader.ReadString();
		}
		return flag;
	}
}
