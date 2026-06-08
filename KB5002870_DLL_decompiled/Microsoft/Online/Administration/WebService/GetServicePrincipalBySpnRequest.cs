using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "GetServicePrincipalBySpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class GetServicePrincipalBySpnRequest : Request
{
	private string ServicePrincipalNameField;

	[DataMember]
	public string ServicePrincipalName
	{
		get
		{
			return ServicePrincipalNameField;
		}
		set
		{
			ServicePrincipalNameField = value;
		}
	}
}
