using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ListServicePrincipalCredentialsByAppPrincipalIdResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListServicePrincipalCredentialsByAppPrincipalIdResponse : Response
{
	private ServicePrincipalCredential[] ReturnValueField;

	[DataMember]
	public ServicePrincipalCredential[] ReturnValue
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
