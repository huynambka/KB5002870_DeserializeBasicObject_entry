using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CurrencyInformation", ValueObject = true, ServerTypeId = "{80ffc784-b438-41fb-a239-3ca1382c80df}")]
public class CurrencyInformation : ClientValueObject
{
	private string m_displayString;

	private string m_lCID;

	[Remote]
	public string DisplayString => m_displayString;

	[Remote]
	public string LCID => m_lCID;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{80ffc784-b438-41fb-a239-3ca1382c80df}";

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
		writer.WriteAttributeString("Name", "DisplayString");
		DataConvert.WriteValueToXmlElement(writer, (object)DisplayString, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LCID");
		DataConvert.WriteValueToXmlElement(writer, (object)LCID, serializationContext);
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
		case "DisplayString":
			flag = true;
			reader.ReadName();
			m_displayString = reader.ReadString();
			break;
		case "LCID":
			flag = true;
			reader.ReadName();
			m_lCID = reader.ReadString();
			break;
		}
		return flag;
	}
}
