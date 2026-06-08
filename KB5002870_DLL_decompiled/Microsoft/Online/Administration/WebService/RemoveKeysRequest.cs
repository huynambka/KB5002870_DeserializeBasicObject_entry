using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RemoveKeysRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RemoveKeysRequest : Request
{
	private Guid KeyGroupIdField;

	private Guid[] KeyIdsField;

	[DataMember]
	public Guid KeyGroupId
	{
		get
		{
			return KeyGroupIdField;
		}
		set
		{
			KeyGroupIdField = value;
		}
	}

	[DataMember]
	public Guid[] KeyIds
	{
		get
		{
			return KeyIdsField;
		}
		set
		{
			KeyIdsField = value;
		}
	}
}
