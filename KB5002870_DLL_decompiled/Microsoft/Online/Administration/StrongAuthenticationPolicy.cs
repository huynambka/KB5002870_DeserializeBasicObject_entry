using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "StrongAuthenticationPolicy", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class StrongAuthenticationPolicy : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private bool EnabledField;

	private RelyingPartyStrongAuthenticationPolicy[] RelyingPartyStrongAuthenticationPolicyField;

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
	public bool Enabled
	{
		get
		{
			return EnabledField;
		}
		set
		{
			EnabledField = value;
		}
	}

	[DataMember]
	public RelyingPartyStrongAuthenticationPolicy[] RelyingPartyStrongAuthenticationPolicy
	{
		get
		{
			return RelyingPartyStrongAuthenticationPolicyField;
		}
		set
		{
			RelyingPartyStrongAuthenticationPolicyField = value;
		}
	}
}
