using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Language", ValueObject = true, ServerTypeId = "{eae9f1b5-1ae9-417b-9a8b-04a1b4c05a4b}")]
public class Language : ClientValueObject
{
	private string m_displayName;

	private string m_languageTag;

	private int m_lcid;

	[Remote]
	public string DisplayName => m_displayName;

	[Remote]
	public string LanguageTag => m_languageTag;

	[Remote]
	public int Lcid => m_lcid;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{eae9f1b5-1ae9-417b-9a8b-04a1b4c05a4b}";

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
		writer.WriteAttributeString("Name", "DisplayName");
		DataConvert.WriteValueToXmlElement(writer, (object)DisplayName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LanguageTag");
		DataConvert.WriteValueToXmlElement(writer, (object)LanguageTag, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Lcid");
		DataConvert.WriteValueToXmlElement(writer, (object)Lcid, serializationContext);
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
		case "DisplayName":
			flag = true;
			reader.ReadName();
			m_displayName = reader.ReadString();
			break;
		case "LanguageTag":
			flag = true;
			reader.ReadName();
			m_languageTag = reader.ReadString();
			break;
		case "Lcid":
			flag = true;
			reader.ReadName();
			m_lcid = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
