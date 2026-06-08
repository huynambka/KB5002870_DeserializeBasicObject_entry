using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RemoveGroupMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RemoveGroupMembersRequest : Request
{
	private GroupMember[] GroupMembersField;

	private Guid GroupObjectIdField;

	[DataMember]
	public GroupMember[] GroupMembers
	{
		get
		{
			return GroupMembersField;
		}
		set
		{
			GroupMembersField = value;
		}
	}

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
}
