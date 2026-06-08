using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CustomerKeyInfo", ValueObject = true, ServerTypeId = "{cdc51c4d-1c56-41e9-8e38-d75217a70b85}")]
public class CustomerKeyInfo : ClientValueObject
{
	private CustomerKeyVaultInfo m_primaryKeyVault;

	private CustomerKeyVaultInfo m_secondaryKeyVault;

	[Remote]
	public CustomerKeyVaultInfo PrimaryKeyVault
	{
		get
		{
			return m_primaryKeyVault;
		}
		set
		{
			m_primaryKeyVault = value;
		}
	}

	[Remote]
	public CustomerKeyVaultInfo SecondaryKeyVault
	{
		get
		{
			return m_secondaryKeyVault;
		}
		set
		{
			m_secondaryKeyVault = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{cdc51c4d-1c56-41e9-8e38-d75217a70b85}";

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
		writer.WriteAttributeString("Name", "PrimaryKeyVault");
		DataConvert.WriteValueToXmlElement(writer, (object)PrimaryKeyVault, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SecondaryKeyVault");
		DataConvert.WriteValueToXmlElement(writer, (object)SecondaryKeyVault, serializationContext);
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
		case "PrimaryKeyVault":
			flag = true;
			reader.ReadName();
			m_primaryKeyVault = reader.Read<CustomerKeyVaultInfo>();
			break;
		case "SecondaryKeyVault":
			flag = true;
			reader.ReadName();
			m_secondaryKeyVault = reader.Read<CustomerKeyVaultInfo>();
			break;
		}
		return flag;
	}
}
