using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "UserExtended", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class UserExtended : User
{
	private string PasswordField;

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
}
