using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "AddPartnerRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AddPartnerRequest : Request
{
	private AuthorizedService[] AuthorizedServicesField;

	private ContractType? ContractTypeField;

	private Guid PartnerTenantIdField;

	[DataMember]
	public AuthorizedService[] AuthorizedServices
	{
		get
		{
			return AuthorizedServicesField;
		}
		set
		{
			AuthorizedServicesField = value;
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
	public Guid PartnerTenantId
	{
		get
		{
			return PartnerTenantIdField;
		}
		set
		{
			PartnerTenantIdField = value;
		}
	}
}
