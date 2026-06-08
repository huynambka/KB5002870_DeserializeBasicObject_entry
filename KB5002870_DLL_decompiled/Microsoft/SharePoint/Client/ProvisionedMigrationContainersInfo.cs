using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ProvisionedMigrationContainersInfo", ValueObject = true, ServerTypeId = "{f562770d-c45c-4080-9b5d-cddec7d1fc15}")]
public class ProvisionedMigrationContainersInfo : ClientValueObject
{
	private string m_dataContainerUri;

	private byte[] m_encryptionKey;

	private string m_metadataContainerUri;

	[Remote]
	public string DataContainerUri
	{
		get
		{
			return m_dataContainerUri;
		}
		set
		{
			m_dataContainerUri = value;
		}
	}

	[Remote]
	public byte[] EncryptionKey
	{
		get
		{
			return m_encryptionKey;
		}
		set
		{
			m_encryptionKey = value;
		}
	}

	[Remote]
	public string MetadataContainerUri
	{
		get
		{
			return m_metadataContainerUri;
		}
		set
		{
			m_metadataContainerUri = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{f562770d-c45c-4080-9b5d-cddec7d1fc15}";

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
		writer.WriteAttributeString("Name", "DataContainerUri");
		DataConvert.WriteValueToXmlElement(writer, (object)DataContainerUri, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "EncryptionKey");
		DataConvert.WriteValueToXmlElement(writer, (object)EncryptionKey, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "MetadataContainerUri");
		DataConvert.WriteValueToXmlElement(writer, (object)MetadataContainerUri, serializationContext);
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
		case "DataContainerUri":
			flag = true;
			reader.ReadName();
			m_dataContainerUri = reader.ReadString();
			break;
		case "EncryptionKey":
			flag = true;
			reader.ReadName();
			m_encryptionKey = reader.ReadByteArray();
			break;
		case "MetadataContainerUri":
			flag = true;
			reader.ReadName();
			m_metadataContainerUri = reader.ReadString();
			break;
		}
		return flag;
	}
}
