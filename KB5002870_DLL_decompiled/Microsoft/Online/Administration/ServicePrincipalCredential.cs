using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "ServicePrincipalCredential", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ServicePrincipalCredential : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private byte[] ApplicationKeyIdentifierField;

	private DateTime? EndDateField;

	private Guid? KeyGroupIdField;

	private Guid? KeyIdField;

	private byte[] KeyReferenceField;

	private DateTime? StartDateField;

	private ServicePrincipalCredentialType TypeField;

	private ServicePrincipalCredentialUsage? UsageField;

	private string ValueField;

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
	public Guid? KeyGroupId
	{
		get
		{
			return KeyGroupIdField;
		}
		set
		{
			KeyGroupIdField = value;
		}
	}

	[DataMember]
	public Guid? KeyId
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
	public byte[] KeyReference
	{
		get
		{
			return KeyReferenceField;
		}
		set
		{
			KeyReferenceField = value;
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
	public ServicePrincipalCredentialType Type
	{
		get
		{
			return TypeField;
		}
		set
		{
			TypeField = value;
		}
	}

	[DataMember]
	public ServicePrincipalCredentialUsage? Usage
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

	[DataMember]
	public string Value
	{
		get
		{
			return ValueField;
		}
		set
		{
			ValueField = value;
		}
	}
}
