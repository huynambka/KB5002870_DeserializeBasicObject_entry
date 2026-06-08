using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.WebResponseInfo", ValueObject = true, ServerTypeId = "{73b6054a-aa40-41e4-a34f-5a6f898e6d4f}")]
public class WebResponseInfo : ClientValueObject
{
	private string m_body;

	private IDictionary<string, string> m_headers;

	private int m_statusCode;

	[Remote]
	public string Body
	{
		get
		{
			return m_body;
		}
		set
		{
			m_body = value;
		}
	}

	[Remote]
	public IDictionary<string, string> Headers
	{
		get
		{
			return m_headers;
		}
		set
		{
			m_headers = value;
		}
	}

	[Remote]
	public int StatusCode
	{
		get
		{
			return m_statusCode;
		}
		set
		{
			m_statusCode = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{73b6054a-aa40-41e4-a34f-5a6f898e6d4f}";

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
		writer.WriteAttributeString("Name", "Body");
		DataConvert.WriteValueToXmlElement(writer, (object)Body, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Headers");
		DataConvert.WriteValueToXmlElement(writer, (object)Headers, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "StatusCode");
		DataConvert.WriteValueToXmlElement(writer, (object)StatusCode, serializationContext);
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
		case "Body":
			flag = true;
			reader.ReadName();
			m_body = reader.ReadString();
			break;
		case "Headers":
			flag = true;
			reader.ReadName();
			m_headers = reader.ReadDictionary<string>();
			break;
		case "StatusCode":
			flag = true;
			reader.ReadName();
			m_statusCode = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
