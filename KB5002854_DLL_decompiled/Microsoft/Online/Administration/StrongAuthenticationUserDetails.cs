using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "StrongAuthenticationUserDetails", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class StrongAuthenticationUserDetails : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string AlternativePhoneNumberField;

	private string EmailField;

	private string OldPinField;

	private string PhoneNumberField;

	private string PinField;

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
	public string AlternativePhoneNumber
	{
		get
		{
			return AlternativePhoneNumberField;
		}
		set
		{
			AlternativePhoneNumberField = value;
		}
	}

	[DataMember]
	public string Email
	{
		get
		{
			return EmailField;
		}
		set
		{
			EmailField = value;
		}
	}

	[DataMember]
	public string OldPin
	{
		get
		{
			return OldPinField;
		}
		set
		{
			OldPinField = value;
		}
	}

	[DataMember]
	public string PhoneNumber
	{
		get
		{
			return PhoneNumberField;
		}
		set
		{
			PhoneNumberField = value;
		}
	}

	[DataMember]
	public string Pin
	{
		get
		{
			return PinField;
		}
		set
		{
			PinField = value;
		}
	}
}
