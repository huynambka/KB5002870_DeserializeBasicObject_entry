using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "GetUserByUpnForStrongAuthenticationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class GetUserByUpnForStrongAuthenticationRequest : Request
{
	private bool? ReturnDeletedUsersField;

	private string UserPrincipalNameField;

	[DataMember]
	public bool? ReturnDeletedUsers
	{
		get
		{
			return ReturnDeletedUsersField;
		}
		set
		{
			ReturnDeletedUsersField = value;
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
