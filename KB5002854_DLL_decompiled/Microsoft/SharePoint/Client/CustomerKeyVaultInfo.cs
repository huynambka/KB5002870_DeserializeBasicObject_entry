using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CustomerKeyVaultInfo", ValueObject = true, ServerTypeId = "{19d15bc5-c167-4d4f-a469-a9d7de4bdcc1}")]
public class CustomerKeyVaultInfo : ClientValueObject
{
	private string m_keyName;

	private Guid m_keyVersion;

	private string m_vaultName;

	[Remote]
	public string KeyName
	{
		get
		{
			return m_keyName;
		}
		set
		{
			m_keyName = value;
		}
	}

	[Remote]
	public Guid KeyVersion
	{
		get
		{
			return m_keyVersion;
		}
		set
		{
			m_keyVersion = value;
		}
	}

	[Remote]
	public string VaultName
	{
		get
		{
			return m_vaultName;
		}
		set
		{
			m_vaultName = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{19d15bc5-c167-4d4f-a469-a9d7de4bdcc1}";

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
		writer.WriteAttributeString("Name", "KeyName");
		DataConvert.WriteValueToXmlElement(writer, (object)KeyName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "KeyVersion");
		DataConvert.WriteValueToXmlElement(writer, (object)KeyVersion, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "VaultName");
		DataConvert.WriteValueToXmlElement(writer, (object)VaultName, serializationContext);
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
		case "KeyName":
			flag = true;
			reader.ReadName();
			m_keyName = reader.ReadString();
			break;
		case "KeyVersion":
			flag = true;
			reader.ReadName();
			m_keyVersion = reader.ReadGuid();
			break;
		case "VaultName":
			flag = true;
			reader.ReadName();
			m_vaultName = reader.ReadString();
			break;
		}
		return flag;
	}
}
