using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "DomainSearchFilter", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DomainSearchFilter : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private DomainAuthenticationType? AuthenticationField;

	private DomainCapabilities? CapabilityField;

	private DomainStatus? StatusField;

	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember]
	public DomainAuthenticationType? Authentication
	{
		get
		{
			return AuthenticationField;
		}
		set
		{
			AuthenticationField = value;
		}
	}

	[DataMember]
	public DomainCapabilities? Capability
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

	[DataMember]
	public DomainStatus? Status
	{
		get
		{
			return StatusField;
		}
		set
		{
			StatusField = value;
		}
	}
}
