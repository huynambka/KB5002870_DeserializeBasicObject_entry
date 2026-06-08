using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ListAccountSkusRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListAccountSkusRequest : Request
{
	private Guid? AccountIdField;

	[DataMember]
	public Guid? AccountId
	{
		get
		{
			return AccountIdField;
		}
		set
		{
			AccountIdField = value;
		}
	}
}
