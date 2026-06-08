using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "VerifyDomainCapabilityRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class VerifyDomainCapabilityRequest : Request
{
	private DomainCapabilities CapabilitiesField;

	private string DomainNameField;

	[DataMember]
	public DomainCapabilities Capabilities
	{
		get
		{
			return CapabilitiesField;
		}
		set
		{
			CapabilitiesField = value;
		}
	}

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
}
