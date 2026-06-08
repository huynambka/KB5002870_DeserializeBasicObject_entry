using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "StrongAuthenticationRequirement", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class StrongAuthenticationRequirement : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string RelyingPartyField;

	private DateTime RememberDevicesNotIssuedBeforeField;

	private string StateField;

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
	public string RelyingParty
	{
		get
		{
			return RelyingPartyField;
		}
		set
		{
			RelyingPartyField = value;
		}
	}

	[DataMember]
	public DateTime RememberDevicesNotIssuedBefore
	{
		get
		{
			return RememberDevicesNotIssuedBeforeField;
		}
		set
		{
			RememberDevicesNotIssuedBeforeField = value;
		}
	}

	[DataMember]
	public string State
	{
		get
		{
			return StateField;
		}
		set
		{
			StateField = value;
		}
	}
}
