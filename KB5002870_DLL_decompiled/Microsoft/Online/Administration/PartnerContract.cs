using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "PartnerContract", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class PartnerContract : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private ContractType? ContractTypeField;

	private string DefaultDomainNameField;

	private string NameField;

	private Guid ObjectIdField;

	private Guid PartnerContextField;

	private Guid TenantIdField;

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
	public ContractType? ContractType
	{
		get
		{
			return ContractTypeField;
		}
		set
		{
			ContractTypeField = value;
		}
	}

	[DataMember]
	public string DefaultDomainName
	{
		get
		{
			return DefaultDomainNameField;
		}
		set
		{
			DefaultDomainNameField = value;
		}
	}

	[DataMember]
	public string Name
	{
		get
		{
			return NameField;
		}
		set
		{
			NameField = value;
		}
	}

	[DataMember]
	public Guid ObjectId
	{
		get
		{
			return ObjectIdField;
		}
		set
		{
			ObjectIdField = value;
		}
	}

	[DataMember]
	public Guid PartnerContext
	{
		get
		{
			return PartnerContextField;
		}
		set
		{
			PartnerContextField = value;
		}
	}

	[DataMember]
	public Guid TenantId
	{
		get
		{
			return TenantIdField;
		}
		set
		{
			TenantIdField = value;
		}
	}
}
