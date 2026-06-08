using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.MicroService.MicroServiceWorkItemProperties", ValueObject = true, ServerTypeId = "{f2e085ed-37b2-475c-a839-1e0535161589}")]
public class MicroServiceWorkItemProperties : ClientValueObject
{
	private string m_apiPath;

	private IDictionary<string, object> m_customProperties;

	private IDictionary<string, string> m_httpHeaders;

	private string m_microServiceName;

	private RequestType m_requestType;

	[Remote]
	public string ApiPath
	{
		get
		{
			return m_apiPath;
		}
		set
		{
			m_apiPath = value;
		}
	}

	[Remote]
	public IDictionary<string, object> CustomProperties
	{
		get
		{
			return m_customProperties;
		}
		set
		{
			m_customProperties = value;
		}
	}

	[Remote]
	public IDictionary<string, string> HttpHeaders
	{
		get
		{
			return m_httpHeaders;
		}
		set
		{
			m_httpHeaders = value;
		}
	}

	[Remote]
	public string MicroServiceName
	{
		get
		{
			return m_microServiceName;
		}
		set
		{
			m_microServiceName = value;
		}
	}

	[Remote]
	public RequestType RequestType
	{
		get
		{
			return m_requestType;
		}
		set
		{
			m_requestType = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{f2e085ed-37b2-475c-a839-1e0535161589}";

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
		writer.WriteAttributeString("Name", "ApiPath");
		DataConvert.WriteValueToXmlElement(writer, (object)ApiPath, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "CustomProperties");
		DataConvert.WriteValueToXmlElement(writer, (object)CustomProperties, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "HttpHeaders");
		DataConvert.WriteValueToXmlElement(writer, (object)HttpHeaders, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "MicroServiceName");
		DataConvert.WriteValueToXmlElement(writer, (object)MicroServiceName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RequestType");
		DataConvert.WriteValueToXmlElement(writer, (object)RequestType, serializationContext);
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
		case "ApiPath":
			flag = true;
			reader.ReadName();
			m_apiPath = reader.ReadString();
			break;
		case "CustomProperties":
			flag = true;
			reader.ReadName();
			m_customProperties = reader.ReadDictionary<object>();
			break;
		case "HttpHeaders":
			flag = true;
			reader.ReadName();
			m_httpHeaders = reader.ReadDictionary<string>();
			break;
		case "MicroServiceName":
			flag = true;
			reader.ReadName();
			m_microServiceName = reader.ReadString();
			break;
		case "RequestType":
			flag = true;
			reader.ReadName();
			m_requestType = reader.ReadEnum<RequestType>();
			break;
		}
		return flag;
	}
}
