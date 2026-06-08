using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "DomainCapabilitySetException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DomainCapabilitySetException : DomainDataOperationException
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
