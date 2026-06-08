using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RemovePartnerRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RemovePartnerRequest : Request
{
	private Guid ContractIdField;

	private Guid PartnerTenantIdField;

	[DataMember]
	public Guid ContractId
	{
		get
		{
			return ContractIdField;
		}
		set
		{
			ContractIdField = value;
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
