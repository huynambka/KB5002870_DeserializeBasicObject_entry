using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "PartnerContractSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class PartnerContractSearchDefinition : SearchDefinition
{
	private string DomainNameField;

	private Guid? ManagedTenantIdField;

	private PartnerContractSearchKey SearchKeyField;

	[DataMember]
	public string DomainName
	{
		get
		{
			return DomainNameField;
		}
		set
		{
			DomainNameField = value;
		}
	}

	[DataMember]
	public Guid? ManagedTenantId
	{
		get
		{
			return ManagedTenantIdField;
		}
		set
		{
			ManagedTenantIdField = value;
		}
	}

	[DataMember]
	public PartnerContractSearchKey SearchKey
	{
		get
		{
			return SearchKeyField;
		}
		set
		{
			SearchKeyField = value;
		}
	}
}
