using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "DeleteApplicationPasswordRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DeleteApplicationPasswordRequest : Request
{
	private string PasswordIdField;

	private string UserPrincipalNameField;

	[DataMember]
	public string PasswordId
	{
		get
		{
			return PasswordIdField;
		}
		set
		{
			PasswordIdField = value;
		}
	}

	[DataMember]
	public string UserPrincipalName
	{
		get
		{
			return UserPrincipalNameField;
		}
		set
		{
			UserPrincipalNameField = value;
		}
	}
}
