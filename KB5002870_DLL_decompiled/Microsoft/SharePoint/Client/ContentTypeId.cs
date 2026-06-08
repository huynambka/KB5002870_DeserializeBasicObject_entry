using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ContentTypeId", ValueObject = true, ServerTypeId = "{da0f1e90-296f-480e-bc27-cefe51eff241}")]
public sealed class ContentTypeId : ClientValueObject
{
	private string m_stringValue;

	[Remote]
	public string StringValue => m_stringValue;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{da0f1e90-296f-480e-bc27-cefe51eff241}";

	public override string ToString()
	{
		return StringValue;
	}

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
		writer.WriteAttributeString("Name", "StringValue");
		DataConvert.WriteValueToXmlElement(writer, (object)StringValue, serializationContext);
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
		string text;
		if ((text = peekedName) != null && text == "StringValue")
		{
			flag = true;
			reader.ReadName();
			m_stringValue = reader.ReadString();
		}
		return flag;
	}
}
