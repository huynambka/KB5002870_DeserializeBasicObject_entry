using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "DeleteDelegationEntryRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DeleteDelegationEntryRequest : Request
{
	private DelegationEntry DelegationEntryField;

	[DataMember]
	public DelegationEntry DelegationEntry
	{
		get
		{
			return DelegationEntryField;
		}
		set
		{
			DelegationEntryField = value;
		}
	}
}
