using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "UserPreference", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class UserPreference : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string[] AlternateEmailAddressesField;

	private string[] AlternateMobilePhonesField;

	private string LanguageField;

	private string MobilePhoneField;

	private StrongAuthenticationMethod[] StrongAuthenticationMethodsField;

	private StrongAuthenticationUserDetails StrongAuthenticationUserDetailsField;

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
	public string[] AlternateEmailAddresses
	{
		get
		{
			return AlternateEmailAddressesField;
		}
		set
		{
			AlternateEmailAddressesField = value;
		}
	}

	[DataMember]
	public string[] AlternateMobilePhones
	{
		get
		{
			return AlternateMobilePhonesField;
		}
		set
		{
			AlternateMobilePhonesField = value;
		}
	}

	[DataMember]
	public string Language
	{
		get
		{
			return LanguageField;
		}
		set
		{
			LanguageField = value;
		}
	}

	[DataMember]
	public string MobilePhone
	{
		get
		{
			return MobilePhoneField;
		}
		set
		{
			MobilePhoneField = value;
		}
	}

	[DataMember]
	public StrongAuthenticationMethod[] StrongAuthenticationMethods
	{
		get
		{
			return StrongAuthenticationMethodsField;
		}
		set
		{
			StrongAuthenticationMethodsField = value;
		}
	}

	[DataMember]
	public StrongAuthenticationUserDetails StrongAuthenticationUserDetails
	{
		get
		{
			return StrongAuthenticationUserDetailsField;
		}
		set
		{
			StrongAuthenticationUserDetailsField = value;
		}
	}
}
