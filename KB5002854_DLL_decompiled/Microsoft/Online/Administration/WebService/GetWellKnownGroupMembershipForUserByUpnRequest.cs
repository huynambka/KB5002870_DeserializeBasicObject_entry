using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "GetWellKnownGroupMembershipForUserByUpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class GetWellKnownGroupMembershipForUserByUpnRequest : Request
{
	private string UserPrincipalNameField;

	private string[] WellKnownGroupsField;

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

	[DataMember]
	public string[] WellKnownGroups
	{
		get
		{
			return WellKnownGroupsField;
		}
		set
		{
			WellKnownGroupsField = value;
		}
	}
}
