using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RemoveUserViewByNameRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RemoveUserViewByNameRequest : Request
{
	private string ViewNameField;

	[DataMember]
	public string ViewName
	{
		get
		{
			return ViewNameField;
		}
		set
		{
			ViewNameField = value;
		}
	}
}
