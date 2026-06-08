using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "GetUserByLiveIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class GetUserByLiveIdRequest : Request
{
	private string LiveIdField;

	[DataMember]
	public string LiveId
	{
		get
		{
			return LiveIdField;
		}
		set
		{
			LiveIdField = value;
		}
	}
}
