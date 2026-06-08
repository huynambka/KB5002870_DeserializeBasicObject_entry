using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "LookupObjectNameByIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class LookupObjectNameByIdRequest : Request
{
	private Guid[] IdListField;

	[DataMember]
	public Guid[] IdList
	{
		get
		{
			return IdListField;
		}
		set
		{
			IdListField = value;
		}
	}
}
