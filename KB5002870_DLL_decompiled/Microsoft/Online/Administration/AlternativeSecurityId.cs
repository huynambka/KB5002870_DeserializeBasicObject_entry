using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "AlternativeSecurityId", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AlternativeSecurityId : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string IdentityProviderField;

	private byte[] KeyField;

	private int TypeField;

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
	public string IdentityProvider
	{
		get
		{
			return IdentityProviderField;
		}
		set
		{
			IdentityProviderField = value;
		}
	}

	[DataMember]
	public byte[] Key
	{
		get
		{
			return KeyField;
		}
		set
		{
			KeyField = value;
		}
	}

	[DataMember]
	public int Type
	{
		get
		{
			return TypeField;
		}
		set
		{
			TypeField = value;
		}
	}
}
