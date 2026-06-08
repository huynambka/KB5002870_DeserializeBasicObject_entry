using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "ListPartnerContractResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListPartnerContractResults : ListResults
{
	private PartnerContract[] ResultsField;

	[DataMember]
	public PartnerContract[] Results
	{
		get
		{
			return ResultsField;
		}
		set
		{
			ResultsField = value;
		}
	}
}
