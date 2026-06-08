using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.WebCreationInformation", ValueObject = true, ServerTypeId = "{8f9e9fbe-189e-492f-884f-98f9ef9cc4d6}")]
public class WebCreationInformation : ClientValueObject
{
	private string m_description;

	private int m_language;

	private string m_title;

	private string m_url;

	private bool m_useSamePermissionsAsParentSite;

	private string m_webTemplate;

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
	public int Language
	{
		get
		{
			return m_language;
		}
		set
		{
			m_language = value;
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
	public bool UseSamePermissionsAsParentSite
	{
		get
		{
			return m_useSamePermissionsAsParentSite;
		}
		set
		{
			m_useSamePermissionsAsParentSite = value;
		}
	}

	[Remote]
	public string WebTemplate
	{
		get
		{
			return m_webTemplate;
		}
		set
		{
			m_webTemplate = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{8f9e9fbe-189e-492f-884f-98f9ef9cc4d6}";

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
		writer.WriteAttributeString("Name", "Language");
		DataConvert.WriteValueToXmlElement(writer, (object)Language, serializationContext);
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
		writer.WriteAttributeString("Name", "UseSamePermissionsAsParentSite");
		DataConvert.WriteValueToXmlElement(writer, (object)UseSamePermissionsAsParentSite, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "WebTemplate");
		DataConvert.WriteValueToXmlElement(writer, (object)WebTemplate, serializationContext);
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
		case "Language":
			flag = true;
			reader.ReadName();
			m_language = reader.ReadInt32();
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
		case "UseSamePermissionsAsParentSite":
			flag = true;
			reader.ReadName();
			m_useSamePermissionsAsParentSite = reader.ReadBoolean();
			break;
		case "WebTemplate":
			flag = true;
			reader.ReadName();
			m_webTemplate = reader.ReadString();
			break;
		}
		return flag;
	}
}
