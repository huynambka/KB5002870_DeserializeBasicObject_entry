using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldUserValue", ValueObject = true, ServerTypeId = "{c956ab54-16bd-4c18-89d2-996f57282a6f}")]
public sealed class FieldUserValue : FieldLookupValue
{
	private string m_email;

	[Remote]
	public string Email => m_email;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{c956ab54-16bd-4c18-89d2-996f57282a6f}";

	public static FieldUserValue FromUser(string userName)
	{
		FieldUserValue fieldUserValue = new FieldUserValue();
		fieldUserValue.LookupId = -1;
		fieldUserValue.SetLookupValue(userName);
		return fieldUserValue;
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
		writer.WriteAttributeString("Name", "Email");
		DataConvert.WriteValueToXmlElement(writer, (object)Email, serializationContext);
		writer.WriteEndElement();
		base.WriteToXml(writer, serializationContext);
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = base.InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		string text;
		if ((text = peekedName) != null && text == "Email")
		{
			flag = true;
			reader.ReadName();
			m_email = reader.ReadString();
		}
		return flag;
	}
}
