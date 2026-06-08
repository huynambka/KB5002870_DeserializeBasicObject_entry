using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

[DataContract(Name = "UserLogin", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
internal sealed class UserLoginPii : GeneralPii
{
	[DataMember(Name = "<userlogin:>")]
	public override string Value { get; set; }

	public UserLoginPii()
	{
	}

	public UserLoginPii(string userLoginPii)
	{
		Value = userLoginPii;
	}

	public static implicit operator UserLoginPii(string userLoginPii)
	{
		return new UserLoginPii(userLoginPii);
	}
}
