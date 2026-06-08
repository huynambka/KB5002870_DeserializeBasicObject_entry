using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.EncryptionOption", ValueObject = true, ServerTypeId = "{85614ad4-7a40-49e0-b272-6d1807dbfcc6}")]
public class EncryptionOption : ClientValueObject
{
	private byte[] m_aES256CBCKey;

	[Remote]
	public byte[] AES256CBCKey
	{
		get
		{
			return m_aES256CBCKey;
		}
		set
		{
			m_aES256CBCKey = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{85614ad4-7a40-49e0-b272-6d1807dbfcc6}";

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
		writer.WriteAttributeString("Name", "AES256CBCKey");
		DataConvert.WriteValueToXmlElement(writer, (object)AES256CBCKey, serializationContext);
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
		if ((text = peekedName) != null && text == "AES256CBCKey")
		{
			flag = true;
			reader.ReadName();
			m_aES256CBCKey = reader.ReadByteArray();
		}
		return flag;
	}
}
