using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetDomainAuthenticationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetDomainAuthenticationRequest : Request
{
	private DomainAuthenticationType AuthenticationField;

	private string DomainNameField;

	private DomainFederationSettings FederationSettingsField;

	[DataMember]
	public DomainAuthenticationType Authentication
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

	[DataMember]
	public DomainFederationSettings FederationSettings
	{
		get
		{
			return FederationSettingsField;
		}
		set
		{
			FederationSettingsField = value;
		}
	}
}
