using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.MultiGeoCopyParameters", ValueObject = true, ServerTypeId = "{b9902d98-ef0e-4212-bfaa-0274917287d3}")]
public class MultiGeoCopyParameters : ClientValueObject
{
	private byte[] m_binaryPayload;

	private Guid m_jobId;

	private int m_userId;

	[Remote]
	public byte[] binaryPayload
	{
		get
		{
			return m_binaryPayload;
		}
		set
		{
			m_binaryPayload = value;
		}
	}

	[Remote]
	public Guid jobId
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
	public int userId
	{
		get
		{
			return m_userId;
		}
		set
		{
			m_userId = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{b9902d98-ef0e-4212-bfaa-0274917287d3}";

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
		writer.WriteAttributeString("Name", "binaryPayload");
		DataConvert.WriteValueToXmlElement(writer, (object)binaryPayload, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "jobId");
		DataConvert.WriteValueToXmlElement(writer, (object)jobId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "userId");
		DataConvert.WriteValueToXmlElement(writer, (object)userId, serializationContext);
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
		case "binaryPayload":
			flag = true;
			reader.ReadName();
			m_binaryPayload = reader.ReadByteArray();
			break;
		case "jobId":
			flag = true;
			reader.ReadName();
			m_jobId = reader.ReadGuid();
			break;
		case "userId":
			flag = true;
			reader.ReadName();
			m_userId = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
