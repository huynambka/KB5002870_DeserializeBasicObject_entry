using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SubwebQuery", ValueObject = true, ServerTypeId = "{e3a4d63c-876b-4e24-a972-7664437146fe}")]
public class SubwebQuery : ClientValueObject
{
	private int m_configurationFilter = -1;

	private int m_webTemplateFilter = -1;

	[Remote]
	public int ConfigurationFilter
	{
		get
		{
			return m_configurationFilter;
		}
		set
		{
			m_configurationFilter = value;
		}
	}

	[Remote]
	public int WebTemplateFilter
	{
		get
		{
			return m_webTemplateFilter;
		}
		set
		{
			m_webTemplateFilter = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{e3a4d63c-876b-4e24-a972-7664437146fe}";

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
		writer.WriteAttributeString("Name", "ConfigurationFilter");
		DataConvert.WriteValueToXmlElement(writer, (object)ConfigurationFilter, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "WebTemplateFilter");
		DataConvert.WriteValueToXmlElement(writer, (object)WebTemplateFilter, serializationContext);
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
		case "ConfigurationFilter":
			flag = true;
			reader.ReadName();
			m_configurationFilter = reader.ReadInt32();
			break;
		case "WebTemplateFilter":
			flag = true;
			reader.ReadName();
			m_webTemplateFilter = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
