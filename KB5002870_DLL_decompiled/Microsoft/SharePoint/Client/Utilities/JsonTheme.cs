using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client.Utilities;

[ScriptType("SP.Utilities.JsonTheme", ValueObject = true, ServerTypeId = "{caa8f0b6-1852-4d37-9fe7-565664bd32ab}")]
public class JsonTheme : ClientValueObject
{
	private string m_name;

	private string m_themeJson;

	[Remote]
	public string name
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
	public string themeJson
	{
		get
		{
			return m_themeJson;
		}
		set
		{
			m_themeJson = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{caa8f0b6-1852-4d37-9fe7-565664bd32ab}";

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
		writer.WriteAttributeString("Name", "name");
		DataConvert.WriteValueToXmlElement(writer, (object)name, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "themeJson");
		DataConvert.WriteValueToXmlElement(writer, (object)themeJson, serializationContext);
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
		case "name":
			flag = true;
			reader.ReadName();
			m_name = reader.ReadString();
			break;
		case "themeJson":
			flag = true;
			reader.ReadName();
			m_themeJson = reader.ReadString();
			break;
		}
		return flag;
	}
}
