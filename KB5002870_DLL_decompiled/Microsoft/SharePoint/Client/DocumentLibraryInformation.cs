using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.DocumentLibraryInformation", ValueObject = true, ServerTypeId = "{fb3ddd20-725d-4c42-8c72-34c5efc2a0b4}")]
public sealed class DocumentLibraryInformation : ClientValueObject
{
	private string m_absoluteUrl;

	private DateTime m_modified;

	private string m_modifiedFriendlyDisplay;

	private string m_serverRelativeUrl;

	private string m_title;

	[Remote]
	public string AbsoluteUrl => m_absoluteUrl;

	[Remote]
	public DateTime Modified => m_modified;

	[Remote]
	public string ModifiedFriendlyDisplay => m_modifiedFriendlyDisplay;

	[Remote]
	public string ServerRelativeUrl => m_serverRelativeUrl;

	[Remote]
	public string Title => m_title;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{fb3ddd20-725d-4c42-8c72-34c5efc2a0b4}";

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
		writer.WriteAttributeString("Name", "AbsoluteUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)AbsoluteUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Modified");
		DataConvert.WriteValueToXmlElement(writer, (object)Modified, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ModifiedFriendlyDisplay");
		DataConvert.WriteValueToXmlElement(writer, (object)ModifiedFriendlyDisplay, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ServerRelativeUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)ServerRelativeUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Title");
		DataConvert.WriteValueToXmlElement(writer, (object)Title, serializationContext);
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
		case "AbsoluteUrl":
			flag = true;
			reader.ReadName();
			m_absoluteUrl = reader.ReadString();
			break;
		case "Modified":
			flag = true;
			reader.ReadName();
			m_modified = reader.ReadDateTime();
			break;
		case "ModifiedFriendlyDisplay":
			flag = true;
			reader.ReadName();
			m_modifiedFriendlyDisplay = reader.ReadString();
			break;
		case "ServerRelativeUrl":
			flag = true;
			reader.ReadName();
			m_serverRelativeUrl = reader.ReadString();
			break;
		case "Title":
			flag = true;
			reader.ReadName();
			m_title = reader.ReadString();
			break;
		}
		return flag;
	}
}
