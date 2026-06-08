using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.WebRequestInfo", ValueObject = true, ServerTypeId = "{71aa825d-bc12-422d-a177-d2e63fe68cd9}")]
public class WebRequestInfo : ClientValueObject
{
	private string m_body;

	private IDictionary<string, string> m_headers;

	private string m_method;

	private string m_url;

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
	public string Method
	{
		get
		{
			return m_method;
		}
		set
		{
			m_method = value;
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
	public override string TypeId => "{71aa825d-bc12-422d-a177-d2e63fe68cd9}";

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
		writer.WriteAttributeString("Name", "Method");
		DataConvert.WriteValueToXmlElement(writer, (object)Method, serializationContext);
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
		case "Method":
			flag = true;
			reader.ReadName();
			m_method = reader.ReadString();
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
