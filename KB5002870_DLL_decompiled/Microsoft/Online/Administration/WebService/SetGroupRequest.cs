using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetGroupRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetGroupRequest : Request
{
	private Group GroupField;

	[DataMember]
	public Group Group
	{
		get
		{
			return GroupField;
		}
		set
		{
			GroupField = value;
		}
	}
}
