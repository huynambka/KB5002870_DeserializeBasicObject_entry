using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client.Utilities;

[ScriptType("SP.Utilities.EmailProperties", ValueObject = true, ServerTypeId = "{fab1608d-fdfb-4c8c-bb0a-9b9cc3618a15}")]
public class EmailProperties : ClientValueObject
{
	private IDictionary<string, string> m_additionalHeaders;

	private IEnumerable<string> m_bCC;

	private string m_body;

	private IEnumerable<string> m_cC;

	private string m_from;

	private string m_subject;

	private IEnumerable<string> m_to;

	[Remote]
	public IDictionary<string, string> AdditionalHeaders
	{
		get
		{
			return m_additionalHeaders;
		}
		set
		{
			m_additionalHeaders = value;
		}
	}

	[Remote]
	public IEnumerable<string> BCC
	{
		get
		{
			return m_bCC;
		}
		set
		{
			m_bCC = value;
		}
	}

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
	public IEnumerable<string> CC
	{
		get
		{
			return m_cC;
		}
		set
		{
			m_cC = value;
		}
	}

	[Remote]
	public string From
	{
		get
		{
			return m_from;
		}
		set
		{
			m_from = value;
		}
	}

	[Remote]
	public string Subject
	{
		get
		{
			return m_subject;
		}
		set
		{
			m_subject = value;
		}
	}

	[Remote]
	public IEnumerable<string> To
	{
		get
		{
			return m_to;
		}
		set
		{
			m_to = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{fab1608d-fdfb-4c8c-bb0a-9b9cc3618a15}";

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
		writer.WriteAttributeString("Name", "AdditionalHeaders");
		DataConvert.WriteValueToXmlElement(writer, (object)AdditionalHeaders, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "BCC");
		DataConvert.WriteValueToXmlElement(writer, (object)BCC, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Body");
		DataConvert.WriteValueToXmlElement(writer, (object)Body, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "CC");
		DataConvert.WriteValueToXmlElement(writer, (object)CC, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "From");
		DataConvert.WriteValueToXmlElement(writer, (object)From, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Subject");
		DataConvert.WriteValueToXmlElement(writer, (object)Subject, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "To");
		DataConvert.WriteValueToXmlElement(writer, (object)To, serializationContext);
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
		case "AdditionalHeaders":
			flag = true;
			reader.ReadName();
			m_additionalHeaders = reader.ReadDictionary<string>();
			break;
		case "BCC":
			flag = true;
			reader.ReadName();
			m_bCC = reader.ReadList<string>();
			break;
		case "Body":
			flag = true;
			reader.ReadName();
			m_body = reader.ReadString();
			break;
		case "CC":
			flag = true;
			reader.ReadName();
			m_cC = reader.ReadList<string>();
			break;
		case "From":
			flag = true;
			reader.ReadName();
			m_from = reader.ReadString();
			break;
		case "Subject":
			flag = true;
			reader.ReadName();
			m_subject = reader.ReadString();
			break;
		case "To":
			flag = true;
			reader.ReadName();
			m_to = reader.ReadList<string>();
			break;
		}
		return flag;
	}
}
