using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ListServicePrincipalsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListServicePrincipalsRequest : Request
{
	private ServicePrincipalSearchDefinition ServicePrincipalSearchDefinitionField;

	[DataMember]
	public ServicePrincipalSearchDefinition ServicePrincipalSearchDefinition
	{
		get
		{
			return ServicePrincipalSearchDefinitionField;
		}
		set
		{
			ServicePrincipalSearchDefinitionField = value;
		}
	}
}
