using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RemoveRoleMembersByRoleNameRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RemoveRoleMembersByRoleNameRequest : Request
{
	private RoleMember[] RoleMembersField;

	private string RoleNameField;

	[DataMember]
	public RoleMember[] RoleMembers
	{
		get
		{
			return RoleMembersField;
		}
		set
		{
			RoleMembersField = value;
		}
	}

	[DataMember]
	public string RoleName
	{
		get
		{
			return RoleNameField;
		}
		set
		{
			RoleNameField = value;
		}
	}
}
