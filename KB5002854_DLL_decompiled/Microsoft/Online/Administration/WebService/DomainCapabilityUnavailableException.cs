using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "DomainCapabilityUnavailableException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DomainCapabilityUnavailableException : DomainDataOperationException
{
	private DomainCapabilities CapabilityField;

	[DataMember]
	public DomainCapabilities Capability
	{
		get
		{
			return CapabilityField;
		}
		set
		{
			CapabilityField = value;
		}
	}
}
