using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "RoleMemberSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[KnownType(typeof(RoleScopedMemberSearchDefinition))]
internal class RoleMemberSearchDefinition : SearchDefinition
{
	private string[] IncludedPropertiesField;

	private string[] MemberObjectTypesField;

	private Guid RoleObjectIdField;

	[DataMember]
	public string[] IncludedProperties
	{
		get
		{
			return IncludedPropertiesField;
		}
		set
		{
			IncludedPropertiesField = value;
		}
	}

	[DataMember]
	public string[] MemberObjectTypes
	{
		get
		{
			return MemberObjectTypesField;
		}
		set
		{
			MemberObjectTypesField = value;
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
