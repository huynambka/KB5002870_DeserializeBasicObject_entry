using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetPartnerContractRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetPartnerContractRequest : Request
{
	private PartnerContract ContractField;

	[DataMember]
	public PartnerContract Contract
	{
		get
		{
			return ContractField;
		}
		set
		{
			ContractField = value;
		}
	}
}
