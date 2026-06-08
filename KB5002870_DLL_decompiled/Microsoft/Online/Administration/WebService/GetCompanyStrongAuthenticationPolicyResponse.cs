using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "GetCompanyStrongAuthenticationPolicyResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class GetCompanyStrongAuthenticationPolicyResponse : Response
{
	private StrongAuthenticationPolicy ReturnValueField;

	[DataMember]
	public StrongAuthenticationPolicy ReturnValue
	{
		get
		{
			return ReturnValueField;
		}
		set
		{
			ReturnValueField = value;
		}
	}
}
