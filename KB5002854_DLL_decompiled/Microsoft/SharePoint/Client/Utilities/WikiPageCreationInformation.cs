using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client.Utilities;

[ScriptType("SP.Utilities.WikiPageCreationInformation", ValueObject = true, ServerTypeId = "{9e154aab-8847-4cf9-8bfa-eb8c1ec47926}")]
public class WikiPageCreationInformation : ClientValueObject
{
	private string m_serverRelativeUrl;

	private string m_wikiHtmlContent;

	[Remote]
	public string ServerRelativeUrl
	{
		get
		{
			return m_serverRelativeUrl;
		}
		set
		{
			m_serverRelativeUrl = value;
		}
	}

	[Remote]
	public string WikiHtmlContent
	{
		get
		{
			return m_wikiHtmlContent;
		}
		set
		{
			m_wikiHtmlContent = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{9e154aab-8847-4cf9-8bfa-eb8c1ec47926}";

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
		writer.WriteAttributeString("Name", "ServerRelativeUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)ServerRelativeUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "WikiHtmlContent");
		DataConvert.WriteValueToXmlElement(writer, (object)WikiHtmlContent, serializationContext);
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
		case "ServerRelativeUrl":
			flag = true;
			reader.ReadName();
			m_serverRelativeUrl = reader.ReadString();
			break;
		case "WikiHtmlContent":
			flag = true;
			reader.ReadName();
			m_wikiHtmlContent = reader.ReadString();
			break;
		}
		return flag;
	}
}
