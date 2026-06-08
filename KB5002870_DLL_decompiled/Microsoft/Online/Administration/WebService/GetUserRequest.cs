using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "GetUserRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class GetUserRequest : Request
{
	private Guid ObjectIdField;

	private bool? ReturnDeletedUsersField;

	[DataMember]
	public Guid ObjectId
	{
		get
		{
			return ObjectIdField;
		}
		set
		{
			ObjectIdField = value;
		}
	}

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
}
