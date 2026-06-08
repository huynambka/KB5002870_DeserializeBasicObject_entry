using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AppLicense", ValueObject = true, ServerTypeId = "{d3425bf9-fe82-4957-afda-5fbd21dabb85}")]
public class AppLicense : ClientValueObject
{
	private string m_rawXMLLicenseToken;

	[Remote]
	public string RawXMLLicenseToken => m_rawXMLLicenseToken;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{d3425bf9-fe82-4957-afda-5fbd21dabb85}";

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
		writer.WriteAttributeString("Name", "RawXMLLicenseToken");
		DataConvert.WriteValueToXmlElement(writer, (object)RawXMLLicenseToken, serializationContext);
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
		if ((text = peekedName) != null && text == "RawXMLLicenseToken")
		{
			flag = true;
			reader.ReadName();
			m_rawXMLLicenseToken = reader.ReadString();
		}
		return flag;
	}
}
