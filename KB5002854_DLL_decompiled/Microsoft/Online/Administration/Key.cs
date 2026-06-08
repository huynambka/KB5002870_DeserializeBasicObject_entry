using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "Key", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class Key : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private byte[] ApplicationKeyIdentifierField;

	private byte[] CryptographicKeyValueField;

	private DateTime? EndDateField;

	private Guid KeyIdField;

	private string KeyTypeField;

	private string PasswordKeyValueField;

	private DateTime? StartDateField;

	private string UsageField;

	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember]
	public byte[] ApplicationKeyIdentifier
	{
		get
		{
			return ApplicationKeyIdentifierField;
		}
		set
		{
			ApplicationKeyIdentifierField = value;
		}
	}

	[DataMember]
	public byte[] CryptographicKeyValue
	{
		get
		{
			return CryptographicKeyValueField;
		}
		set
		{
			CryptographicKeyValueField = value;
		}
	}

	[DataMember]
	public DateTime? EndDate
	{
		get
		{
			return EndDateField;
		}
		set
		{
			EndDateField = value;
		}
	}

	[DataMember]
	public Guid KeyId
	{
		get
		{
			return KeyIdField;
		}
		set
		{
			KeyIdField = value;
		}
	}

	[DataMember]
	public string KeyType
	{
		get
		{
			return KeyTypeField;
		}
		set
		{
			KeyTypeField = value;
		}
	}

	[DataMember]
	public string PasswordKeyValue
	{
		get
		{
			return PasswordKeyValueField;
		}
		set
		{
			PasswordKeyValueField = value;
		}
	}

	[DataMember]
	public DateTime? StartDate
	{
		get
		{
			return StartDateField;
		}
		set
		{
			StartDateField = value;
		}
	}

	[DataMember]
	public string Usage
	{
		get
		{
			return UsageField;
		}
		set
		{
			UsageField = value;
		}
	}
}
