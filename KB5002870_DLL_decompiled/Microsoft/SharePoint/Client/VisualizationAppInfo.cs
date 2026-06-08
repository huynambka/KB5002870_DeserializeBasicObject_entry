using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.VisualizationAppInfo", ValueObject = true, ServerTypeId = "{47684720-7a91-4db0-828a-50f42e8678bb}")]
public class VisualizationAppInfo : ClientValueObject
{
	private string m_designUri;

	private Guid m_id;

	private string m_runtimeUri;

	[Remote]
	public string DesignUri
	{
		get
		{
			return m_designUri;
		}
		set
		{
			m_designUri = value;
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	[Remote]
	public string RuntimeUri
	{
		get
		{
			return m_runtimeUri;
		}
		set
		{
			m_runtimeUri = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{47684720-7a91-4db0-828a-50f42e8678bb}";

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
		writer.WriteAttributeString("Name", "DesignUri");
		DataConvert.WriteValueToXmlElement(writer, (object)DesignUri, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RuntimeUri");
		DataConvert.WriteValueToXmlElement(writer, (object)RuntimeUri, serializationContext);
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
		case "DesignUri":
			flag = true;
			reader.ReadName();
			m_designUri = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "RuntimeUri":
			flag = true;
			reader.ReadName();
			m_runtimeUri = reader.ReadString();
			break;
		}
		return flag;
	}
}
