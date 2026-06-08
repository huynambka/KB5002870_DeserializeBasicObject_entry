using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldCalculatedErrorValue", ValueObject = true, ServerTypeId = "{3387286b-36e3-4199-bdca-f20048ce8328}")]
public class FieldCalculatedErrorValue : ClientValueObject
{
	private string m_errorMessage;

	[Remote]
	public string ErrorMessage => m_errorMessage;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{3387286b-36e3-4199-bdca-f20048ce8328}";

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
		writer.WriteAttributeString("Name", "ErrorMessage");
		DataConvert.WriteValueToXmlElement(writer, (object)ErrorMessage, serializationContext);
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
		if ((text = peekedName) != null && text == "ErrorMessage")
		{
			flag = true;
			reader.ReadName();
			m_errorMessage = reader.ReadString();
		}
		return flag;
	}
}
