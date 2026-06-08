using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CopyMigrationInfo", ValueObject = true, ServerTypeId = "{6b7ef931-d5bf-4213-bfb1-509278a9cabf}")]
public class CopyMigrationInfo : ClientValueObject
{
	private byte[] m_encryptionKey;

	private Guid m_jobId;

	private string m_jobQueueUri;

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
	public Guid JobId
	{
		get
		{
			return m_jobId;
		}
		set
		{
			m_jobId = value;
		}
	}

	[Remote]
	public string JobQueueUri
	{
		get
		{
			return m_jobQueueUri;
		}
		set
		{
			m_jobQueueUri = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{6b7ef931-d5bf-4213-bfb1-509278a9cabf}";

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
		writer.WriteAttributeString("Name", "EncryptionKey");
		DataConvert.WriteValueToXmlElement(writer, (object)EncryptionKey, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "JobId");
		DataConvert.WriteValueToXmlElement(writer, (object)JobId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "JobQueueUri");
		DataConvert.WriteValueToXmlElement(writer, (object)JobQueueUri, serializationContext);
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
		case "EncryptionKey":
			flag = true;
			reader.ReadName();
			m_encryptionKey = reader.ReadByteArray();
			break;
		case "JobId":
			flag = true;
			reader.ReadName();
			m_jobId = reader.ReadGuid();
			break;
		case "JobQueueUri":
			flag = true;
			reader.ReadName();
			m_jobQueueUri = reader.ReadString();
			break;
		}
		return flag;
	}
}
