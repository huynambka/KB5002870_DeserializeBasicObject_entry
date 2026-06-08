using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "AddServicePrincipalFromTemplateRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class AddServicePrincipalFromTemplateRequest : Request
{
	private string ServiceTypeNameField;

	[DataMember]
	public string ServiceTypeName
	{
		get
		{
			return ServiceTypeNameField;
		}
		set
		{
			ServiceTypeNameField = value;
		}
	}
}
