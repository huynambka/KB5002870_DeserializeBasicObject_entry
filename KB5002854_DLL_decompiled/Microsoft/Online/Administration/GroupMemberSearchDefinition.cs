using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "GroupMemberSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class GroupMemberSearchDefinition : SearchDefinition
{
	private Guid GroupObjectIdField;

	private string[] IncludedPropertiesField;

	private string[] MemberObjectTypesField;

	[DataMember]
	public Guid GroupObjectId
	{
		get
		{
			return GroupObjectIdField;
		}
		set
		{
			GroupObjectIdField = value;
		}
	}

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
}
