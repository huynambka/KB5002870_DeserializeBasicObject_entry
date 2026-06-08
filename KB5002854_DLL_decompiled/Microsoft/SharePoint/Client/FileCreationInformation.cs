using System;
using System.ComponentModel;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FileCreationInformation", ValueObject = true, ServerTypeId = "{f5c8173c-cae6-4469-a7af-3879ca3c617c}")]
public class FileCreationInformation : ClientValueObject
{
	private byte[] m_content;

	private Stream m_contentStream;

	private bool m_overwrite;

	private string m_url;

	[Remote]
	public byte[] Content
	{
		get
		{
			return m_content;
		}
		set
		{
			m_content = value;
		}
	}

	[Remote]
	public Stream ContentStream
	{
		get
		{
			return m_contentStream;
		}
		set
		{
			m_contentStream = value;
		}
	}

	[Remote]
	public bool Overwrite
	{
		get
		{
			return m_overwrite;
		}
		set
		{
			m_overwrite = value;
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

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{f5c8173c-cae6-4469-a7af-3879ca3c617c}";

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
		writer.WriteAttributeString("Name", "Content");
		DataConvert.WriteValueToXmlElement(writer, (object)Content, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ContentStream");
		DataConvert.WriteValueToXmlElement(writer, (object)ContentStream, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Overwrite");
		DataConvert.WriteValueToXmlElement(writer, (object)Overwrite, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Url");
		DataConvert.WriteValueToXmlElement(writer, (object)Url, serializationContext);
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
		case "Content":
			flag = true;
			reader.ReadName();
			m_content = reader.ReadByteArray();
			break;
		case "ContentStream":
			flag = true;
			reader.ReadName();
			m_contentStream = reader.ReadStream();
			break;
		case "Overwrite":
			flag = true;
			reader.ReadName();
			m_overwrite = reader.ReadBoolean();
			break;
		case "Url":
			flag = true;
			reader.ReadName();
			m_url = reader.ReadString();
			break;
		}
		return flag;
	}
}
