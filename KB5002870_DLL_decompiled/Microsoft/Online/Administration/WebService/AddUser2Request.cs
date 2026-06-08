using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "AddUser2Request", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AddUser2Request : Request
{
	private bool? ForceChangePasswordField;

	private AccountSkuIdentifier[] LicenseAssignmentField;

	private LicenseOption[] LicenseOptionsField;

	private string PasswordField;

	private User UserField;

	[DataMember]
	public bool? ForceChangePassword
	{
		get
		{
			return ForceChangePasswordField;
		}
		set
		{
			ForceChangePasswordField = value;
		}
	}

	[DataMember]
	public AccountSkuIdentifier[] LicenseAssignment
	{
		get
		{
			return LicenseAssignmentField;
		}
		set
		{
			LicenseAssignmentField = value;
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
	public string Password
	{
		get
		{
			return PasswordField;
		}
		set
		{
			PasswordField = value;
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
