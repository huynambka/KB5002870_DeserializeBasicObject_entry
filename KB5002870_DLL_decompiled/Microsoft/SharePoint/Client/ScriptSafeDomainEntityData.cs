using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ScriptSafeDomainEntityData", ValueObject = true, ServerTypeId = "{5d93b2fa-ed48-47eb-84ce-4b6c2e10f38c}")]
public class ScriptSafeDomainEntityData : ClientValueObject
{
	private string m_domainName;

	[Remote]
	public string DomainName
	{
		get
		{
			return m_domainName;
		}
		set
		{
			m_domainName = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{5d93b2fa-ed48-47eb-84ce-4b6c2e10f38c}";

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
		writer.WriteAttributeString("Name", "DomainName");
		DataConvert.WriteValueToXmlElement(writer, (object)DomainName, serializationContext);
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
		if ((text = peekedName) != null && text == "DomainName")
		{
			flag = true;
			reader.ReadName();
			m_domainName = reader.ReadString();
		}
		return flag;
	}
}
