using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FileSaveBinaryInformation", ValueObject = true, ServerTypeId = "{c3de0784-43e6-4f12-bd0c-f0d9a34ebf93}")]
public class FileSaveBinaryInformation : ClientValueObject
{
	private bool m_checkRequiredFields;

	private byte[] m_content;

	private Stream m_contentStream;

	private string m_eTag;

	private IDictionary<string, object> m_fieldValues;

	[Remote]
	public bool CheckRequiredFields
	{
		get
		{
			return m_checkRequiredFields;
		}
		set
		{
			m_checkRequiredFields = value;
		}
	}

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
	public string ETag
	{
		get
		{
			return m_eTag;
		}
		set
		{
			m_eTag = value;
		}
	}

	[Remote]
	public IDictionary<string, object> FieldValues
	{
		get
		{
			return m_fieldValues;
		}
		set
		{
			m_fieldValues = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{c3de0784-43e6-4f12-bd0c-f0d9a34ebf93}";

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
		writer.WriteAttributeString("Name", "CheckRequiredFields");
		DataConvert.WriteValueToXmlElement(writer, (object)CheckRequiredFields, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Content");
		DataConvert.WriteValueToXmlElement(writer, (object)Content, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ContentStream");
		DataConvert.WriteValueToXmlElement(writer, (object)ContentStream, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ETag");
		DataConvert.WriteValueToXmlElement(writer, (object)ETag, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "FieldValues");
		DataConvert.WriteValueToXmlElement(writer, (object)FieldValues, serializationContext);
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
		case "CheckRequiredFields":
			flag = true;
			reader.ReadName();
			m_checkRequiredFields = reader.ReadBoolean();
			break;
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
		case "ETag":
			flag = true;
			reader.ReadName();
			m_eTag = reader.ReadString();
			break;
		case "FieldValues":
			flag = true;
			reader.ReadName();
			m_fieldValues = reader.ReadDictionary<object>();
			break;
		}
		return flag;
	}
}
