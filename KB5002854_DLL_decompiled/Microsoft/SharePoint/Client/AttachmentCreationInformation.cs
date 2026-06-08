using System;
using System.ComponentModel;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AttachmentCreationInformation", ValueObject = true, ServerTypeId = "{edf6309c-8142-4133-921e-4d6aec35550d}")]
public class AttachmentCreationInformation : ClientValueObject
{
	private Stream m_contentStream;

	private string m_fileName;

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
	public string FileName
	{
		get
		{
			return m_fileName;
		}
		set
		{
			m_fileName = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{edf6309c-8142-4133-921e-4d6aec35550d}";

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
		writer.WriteAttributeString("Name", "ContentStream");
		DataConvert.WriteValueToXmlElement(writer, (object)ContentStream, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "FileName");
		DataConvert.WriteValueToXmlElement(writer, (object)FileName, serializationContext);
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
		case "ContentStream":
			flag = true;
			reader.ReadName();
			m_contentStream = reader.ReadStream();
			break;
		case "FileName":
			flag = true;
			reader.ReadName();
			m_fileName = reader.ReadString();
			break;
		}
		return flag;
	}
}
