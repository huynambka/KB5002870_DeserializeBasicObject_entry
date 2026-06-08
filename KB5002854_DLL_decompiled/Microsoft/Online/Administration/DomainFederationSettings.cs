using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "DomainFederationSettings", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DomainFederationSettings : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string ActiveLogOnUriField;

	private string DefaultInteractiveAuthenticationMethodField;

	private string FederationBrandNameField;

	private string IssuerUriField;

	private string LogOffUriField;

	private string MetadataExchangeUriField;

	private string NextSigningCertificateField;

	private string OpenIdConnectDiscoveryEndpointField;

	private string PassiveLogOnUriField;

	private AuthenticationProtocol? PreferredAuthenticationProtocolField;

	private string SigningCertificateField;

	private bool? SupportsMfaField;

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
	public string ActiveLogOnUri
	{
		get
		{
			return ActiveLogOnUriField;
		}
		set
		{
			ActiveLogOnUriField = value;
		}
	}

	[DataMember]
	public string DefaultInteractiveAuthenticationMethod
	{
		get
		{
			return DefaultInteractiveAuthenticationMethodField;
		}
		set
		{
			DefaultInteractiveAuthenticationMethodField = value;
		}
	}

	[DataMember]
	public string FederationBrandName
	{
		get
		{
			return FederationBrandNameField;
		}
		set
		{
			FederationBrandNameField = value;
		}
	}

	[DataMember]
	public string IssuerUri
	{
		get
		{
			return IssuerUriField;
		}
		set
		{
			IssuerUriField = value;
		}
	}

	[DataMember]
	public string LogOffUri
	{
		get
		{
			return LogOffUriField;
		}
		set
		{
			LogOffUriField = value;
		}
	}

	[DataMember]
	public string MetadataExchangeUri
	{
		get
		{
			return MetadataExchangeUriField;
		}
		set
		{
			MetadataExchangeUriField = value;
		}
	}

	[DataMember]
	public string NextSigningCertificate
	{
		get
		{
			return NextSigningCertificateField;
		}
		set
		{
			NextSigningCertificateField = value;
		}
	}

	[DataMember]
	public string OpenIdConnectDiscoveryEndpoint
	{
		get
		{
			return OpenIdConnectDiscoveryEndpointField;
		}
		set
		{
			OpenIdConnectDiscoveryEndpointField = value;
		}
	}

	[DataMember]
	public string PassiveLogOnUri
	{
		get
		{
			return PassiveLogOnUriField;
		}
		set
		{
			PassiveLogOnUriField = value;
		}
	}

	[DataMember]
	public AuthenticationProtocol? PreferredAuthenticationProtocol
	{
		get
		{
			return PreferredAuthenticationProtocolField;
		}
		set
		{
			PreferredAuthenticationProtocolField = value;
		}
	}

	[DataMember]
	public string SigningCertificate
	{
		get
		{
			return SigningCertificateField;
		}
		set
		{
			SigningCertificateField = value;
		}
	}

	[DataMember]
	public bool? SupportsMfa
	{
		get
		{
			return SupportsMfaField;
		}
		set
		{
			SupportsMfaField = value;
		}
	}
}
