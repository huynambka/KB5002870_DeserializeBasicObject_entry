using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.UserIdInfo", ValueObject = true, ServerTypeId = "{c5c3ae1a-63b6-4f25-a887-54b0b20a28e2}")]
public class UserIdInfo : ClientValueObject
{
	private string m_nameId;

	private string m_nameIdIssuer;

	[Remote]
	public string NameId => m_nameId;

	[Remote]
	public string NameIdIssuer => m_nameIdIssuer;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{c5c3ae1a-63b6-4f25-a887-54b0b20a28e2}";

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
		writer.WriteAttributeString("Name", "NameId");
		DataConvert.WriteValueToXmlElement(writer, (object)NameId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "NameIdIssuer");
		DataConvert.WriteValueToXmlElement(writer, (object)NameIdIssuer, serializationContext);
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
		case "NameId":
			flag = true;
			reader.ReadName();
			m_nameId = reader.ReadString();
			break;
		case "NameIdIssuer":
			flag = true;
			reader.ReadName();
			m_nameIdIssuer = reader.ReadString();
			break;
		}
		return flag;
	}
}
