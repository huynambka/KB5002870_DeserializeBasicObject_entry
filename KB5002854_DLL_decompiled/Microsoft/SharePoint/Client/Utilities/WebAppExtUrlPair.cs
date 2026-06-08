using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client.Utilities;

[ScriptType("SP.Utilities.WebAppExtUrlPair", ValueObject = true, ServerTypeId = "{65ab7214-194d-4ded-b1c9-0a2e01e30c81}")]
public class WebAppExtUrlPair : ClientValueObject
{
	private string m_ext;

	private string m_wacUrl;

	[Remote]
	public string Ext
	{
		get
		{
			return m_ext;
		}
		set
		{
			m_ext = value;
		}
	}

	[Remote]
	public string WacUrl
	{
		get
		{
			return m_wacUrl;
		}
		set
		{
			m_wacUrl = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{65ab7214-194d-4ded-b1c9-0a2e01e30c81}";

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
		writer.WriteAttributeString("Name", "Ext");
		DataConvert.WriteValueToXmlElement(writer, (object)Ext, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "WacUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)WacUrl, serializationContext);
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
		case "Ext":
			flag = true;
			reader.ReadName();
			m_ext = reader.ReadString();
			break;
		case "WacUrl":
			flag = true;
			reader.ReadName();
			m_wacUrl = reader.ReadString();
			break;
		}
		return flag;
	}
}
