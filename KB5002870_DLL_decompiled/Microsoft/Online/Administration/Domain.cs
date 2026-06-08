using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "Domain", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class Domain : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private DomainAuthenticationType? AuthenticationField;

	private DomainCapabilities? CapabilitiesField;

	private bool? IsDefaultField;

	private bool? IsInitialField;

	private string NameField;

	private string RootDomainField;

	private DomainStatus? StatusField;

	private DomainVerificationMethod? VerificationMethodField;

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
	public DomainCapabilities? Capabilities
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
	public bool? IsDefault
	{
		get
		{
			return IsDefaultField;
		}
		set
		{
			IsDefaultField = value;
		}
	}

	[DataMember]
	public bool? IsInitial
	{
		get
		{
			return IsInitialField;
		}
		set
		{
			IsInitialField = value;
		}
	}

	[DataMember]
	public string Name
	{
		get
		{
			return NameField;
		}
		set
		{
			NameField = value;
		}
	}

	[DataMember]
	public string RootDomain
	{
		get
		{
			return RootDomainField;
		}
		set
		{
			RootDomainField = value;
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

	[DataMember]
	public DomainVerificationMethod? VerificationMethod
	{
		get
		{
			return VerificationMethodField;
		}
		set
		{
			VerificationMethodField = value;
		}
	}
}
