using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CustomerKeyStatusInfo", ValueObject = true, ServerTypeId = "{ee8f1d43-6049-424c-bced-6145b6415c2b}")]
public class CustomerKeyStatusInfo : ClientValueObject
{
	private string m_primaryKeyVaultUri;

	private bool m_recoveryEnabled;

	private string m_secondaryKeyVaultUri;

	private CustomerKeyStatus m_status;

	[Remote]
	public string PrimaryKeyVaultUri
	{
		get
		{
			return m_primaryKeyVaultUri;
		}
		set
		{
			m_primaryKeyVaultUri = value;
		}
	}

	[Remote]
	public bool RecoveryEnabled
	{
		get
		{
			return m_recoveryEnabled;
		}
		set
		{
			m_recoveryEnabled = value;
		}
	}

	[Remote]
	public string SecondaryKeyVaultUri
	{
		get
		{
			return m_secondaryKeyVaultUri;
		}
		set
		{
			m_secondaryKeyVaultUri = value;
		}
	}

	[Remote]
	public CustomerKeyStatus Status
	{
		get
		{
			return m_status;
		}
		set
		{
			m_status = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{ee8f1d43-6049-424c-bced-6145b6415c2b}";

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
		writer.WriteAttributeString("Name", "PrimaryKeyVaultUri");
		DataConvert.WriteValueToXmlElement(writer, (object)PrimaryKeyVaultUri, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RecoveryEnabled");
		DataConvert.WriteValueToXmlElement(writer, (object)RecoveryEnabled, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SecondaryKeyVaultUri");
		DataConvert.WriteValueToXmlElement(writer, (object)SecondaryKeyVaultUri, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Status");
		DataConvert.WriteValueToXmlElement(writer, (object)Status, serializationContext);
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
		case "PrimaryKeyVaultUri":
			flag = true;
			reader.ReadName();
			m_primaryKeyVaultUri = reader.ReadString();
			break;
		case "RecoveryEnabled":
			flag = true;
			reader.ReadName();
			m_recoveryEnabled = reader.ReadBoolean();
			break;
		case "SecondaryKeyVaultUri":
			flag = true;
			reader.ReadName();
			m_secondaryKeyVaultUri = reader.ReadString();
			break;
		case "Status":
			flag = true;
			reader.ReadName();
			m_status = reader.ReadEnum<CustomerKeyStatus>();
			break;
		}
		return flag;
	}
}
