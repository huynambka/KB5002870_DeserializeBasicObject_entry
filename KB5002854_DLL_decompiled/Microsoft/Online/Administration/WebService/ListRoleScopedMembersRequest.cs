using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ListRoleScopedMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListRoleScopedMembersRequest : Request
{
	private RoleScopedMemberSearchDefinition RoleMemberSearchDefinitionField;

	[DataMember]
	public RoleScopedMemberSearchDefinition RoleMemberSearchDefinition
	{
		get
		{
			return RoleMemberSearchDefinitionField;
		}
		set
		{
			RoleMemberSearchDefinitionField = value;
		}
	}
}
