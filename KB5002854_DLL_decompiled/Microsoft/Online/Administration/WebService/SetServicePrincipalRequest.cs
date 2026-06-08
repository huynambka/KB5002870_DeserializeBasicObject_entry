using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetServicePrincipalRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetServicePrincipalRequest : Request
{
	private ServicePrincipal ServicePrincipalField;

	[DataMember]
	public ServicePrincipal ServicePrincipal
	{
		get
		{
			return ServicePrincipalField;
		}
		set
		{
			ServicePrincipalField = value;
		}
	}
}
