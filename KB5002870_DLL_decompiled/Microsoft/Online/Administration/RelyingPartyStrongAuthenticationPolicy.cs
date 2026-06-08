using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "RelyingPartyStrongAuthenticationPolicy", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RelyingPartyStrongAuthenticationPolicy : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private TokenClaim[] ClaimWhitelistField;

	private string[] IPWhitelistField;

	private string[] RelyingPartiesField;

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
	public TokenClaim[] ClaimWhitelist
	{
		get
		{
			return ClaimWhitelistField;
		}
		set
		{
			ClaimWhitelistField = value;
		}
	}

	[DataMember]
	public string[] IPWhitelist
	{
		get
		{
			return IPWhitelistField;
		}
		set
		{
			IPWhitelistField = value;
		}
	}

	[DataMember]
	public string[] RelyingParties
	{
		get
		{
			return RelyingPartiesField;
		}
		set
		{
			RelyingPartiesField = value;
		}
	}
}
