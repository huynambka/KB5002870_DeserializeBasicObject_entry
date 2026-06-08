using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetDomainRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetDomainRequest : Request
{
	private Domain DomainField;

	[DataMember]
	public Domain Domain
	{
		get
		{
			return DomainField;
		}
		set
		{
			DomainField = value;
		}
	}
}
