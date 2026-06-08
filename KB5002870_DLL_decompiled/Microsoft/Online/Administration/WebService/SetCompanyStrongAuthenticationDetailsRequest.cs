using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetCompanyStrongAuthenticationDetailsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetCompanyStrongAuthenticationDetailsRequest : Request
{
	private StrongAuthenticationDetails StrongAuthenticationDetailsField;

	[DataMember]
	public StrongAuthenticationDetails StrongAuthenticationDetails
	{
		get
		{
			return StrongAuthenticationDetailsField;
		}
		set
		{
			StrongAuthenticationDetailsField = value;
		}
	}
}
