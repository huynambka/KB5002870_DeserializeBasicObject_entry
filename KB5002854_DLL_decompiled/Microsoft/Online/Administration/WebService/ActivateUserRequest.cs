using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ActivateUserRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ActivateUserRequest : Request
{
	private AccountSkuIdentifier[] AddLicensesField;

	private bool? IsPasswordResetRequiredField;

	private LicenseOption[] LicenseOptionsField;

	private string NewPasswordField;

	private AccountSkuIdentifier[] RemoveLicensesField;

	private User UserField;

	[DataMember]
	public AccountSkuIdentifier[] AddLicenses
	{
		get
		{
			return AddLicensesField;
		}
		set
		{
			AddLicensesField = value;
		}
	}

	[DataMember]
	public bool? IsPasswordResetRequired
	{
		get
		{
			return IsPasswordResetRequiredField;
		}
		set
		{
			IsPasswordResetRequiredField = value;
		}
	}

	[DataMember]
	public LicenseOption[] LicenseOptions
	{
		get
		{
			return LicenseOptionsField;
		}
		set
		{
			LicenseOptionsField = value;
		}
	}

	[DataMember]
	public string NewPassword
	{
		get
		{
			return NewPasswordField;
		}
		set
		{
			NewPasswordField = value;
		}
	}

	[DataMember]
	public AccountSkuIdentifier[] RemoveLicenses
	{
		get
		{
			return RemoveLicensesField;
		}
		set
		{
			RemoveLicensesField = value;
		}
	}

	[DataMember]
	public User User
	{
		get
		{
			return UserField;
		}
		set
		{
			UserField = value;
		}
	}
}
