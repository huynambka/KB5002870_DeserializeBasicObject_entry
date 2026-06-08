using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ChangeToken", ValueObject = true, ServerTypeId = "{41c5be82-b5bf-4b5a-9712-97111fb87686}")]
public sealed class ChangeToken : ClientValueObject
{
	private string m_stringValue;

	[Remote]
	public string StringValue
	{
		get
		{
			return m_stringValue;
		}
		set
		{
			m_stringValue = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{41c5be82-b5bf-4b5a-9712-97111fb87686}";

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
