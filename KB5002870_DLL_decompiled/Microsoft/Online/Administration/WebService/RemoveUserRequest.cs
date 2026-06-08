using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RemoveUserRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RemoveUserRequest : Request
{
	private Guid ObjectIdField;

	private bool? RemoveFromRecycleBinField;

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
	public bool? RemoveFromRecycleBin
	{
		get
		{
			return RemoveFromRecycleBinField;
		}
		set
		{
			RemoveFromRecycleBinField = value;
		}
	}
}
