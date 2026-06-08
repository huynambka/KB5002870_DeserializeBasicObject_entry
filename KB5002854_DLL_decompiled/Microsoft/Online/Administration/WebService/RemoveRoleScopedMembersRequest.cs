using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RemoveRoleScopedMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RemoveRoleScopedMembersRequest : Request
{
	private Guid AdministrativeUnitObjectIdField;

	private RoleScopedMember[] RoleMembersField;

	private Guid RoleObjectIdField;

	[DataMember]
	public Guid AdministrativeUnitObjectId
	{
		get
		{
			return AdministrativeUnitObjectIdField;
		}
		set
		{
			AdministrativeUnitObjectIdField = value;
		}
	}

	[DataMember]
	public RoleScopedMember[] RoleMembers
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
	public Guid RoleObjectId
	{
		get
		{
			return RoleObjectIdField;
		}
		set
		{
			RoleObjectIdField = value;
		}
	}
}
